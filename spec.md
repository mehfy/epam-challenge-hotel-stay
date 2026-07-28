# SkyRoute Hotel Stay Availability — Spec

## Tech Stack

- Backend: .NET 8 Minimal API (C#)
- Frontend: React + JavaScript, styled with Tailwind CSS
- Tests: xUnit 
- Persistence: in-memory only, no auth, no real provider calls

This document defines the domain model, provider contract, API contract, and validation rules. Implementation must conform to this spec; any deviations found during build should be reflected back into this file via a diff/PR, not silently diverged from.

---

## 0. High-Level Architecture

- `Endpoints` (`HotelStay.Api/Endpoints`) — route handlers: parsing, validation, DTO mapping, status codes. No business logic.
- `Services` (`HotelStay.Api/Services`) — `HotelSearchService` fans out to every `IHotelProvider` in parallel and sorts results; `ReservationStore` is the in-memory reservation repo.
- `Providers` (`HotelStay.Api/Providers`) — `IHotelProvider` contract plus the two stubs, each owning its own raw-shape → `NormalizedRoomOffer` mapping.
- `Models` (`HotelStay.Api/Models`) — shared domain types: enums, `NormalizedRoomOffer`, `Reservation`, `Destinations`.
- `Dtos` / `Common` — request/response DTOs and cross-cutting helpers (`ApiResults`, `EnumMapper`).
- Frontend (`hotel-stay-ui/src`) — React components + `api/hotelApi.js`, talks to the API over plain HTTP/JSON.

Search: form → `GET /hotels/search` → validation → `HotelSearchService` (parallel provider calls, per-provider exceptions swallowed) → sorted offers.

Reserve: form → `POST /hotels/reserve` with the echoed offer snapshot → validation + the domestic/international document rule → `ReservationStore` mints a reference and stores the snapshot.

Reservation lookup and destinations are just reads off `ReservationStore` / `Destinations`.

---

## 1. Domain Model

### 1.1 `RoomType` (enum)

```csharp
public enum RoomType
{
    Standard,
    Deluxe,
    Suite
}
```

Both providers' room-type strings map onto this enum. Unrecognized provider room-type strings are dropped from results (logged as a warning), not thrown — a provider adding a new tier shouldn't break search.

### 1.2 `CancellationPolicyType` (enum)

```csharp
public enum CancellationPolicyType
{
    FreeCancellation,   // PremierStays: up to 48h before check-in
    Flexible,           // BudgetNests: up to 24h before check-in
    NonRefundable        // both providers
}
```

### 1.3 `CancellationPolicy` (value object)

```csharp
public record CancellationPolicy(
    CancellationPolicyType Type,
    int? CutoffHoursBeforeCheckIn // null when Type == NonRefundable
);
```

Cutoff hours are fixed per policy type per provider (48h for PremierStays FreeCancellation, 24h for BudgetNests Flexible), not provider-supplied — this keeps display logic (e.g. "free cancellation until {date}") deterministic and avoids trusting a stub to supply a correct-but-untyped number.

### 1.4 `NormalizedRoomOffer` (unified domain model — what `IHotelProvider` returns)

```csharp
public record NormalizedRoomOffer
{
    public required string OfferId { get; init; }         // provider-scoped id, e.g. "premierstays-PS-4021"
    public required string ProviderName { get; init; }    // "PremierStays" | "BudgetNests"
    public required RoomType RoomType { get; init; }
    public required decimal PerNightRate { get; init; }
    public required decimal TotalPrice { get; init; }      // PerNightRate * nights, computed at aggregation time
    public required CancellationPolicy CancellationPolicy { get; init; }

    // Optional / provider-dependent — null when provider doesn't supply it (BudgetNests)
    public IReadOnlyList<string>? Amenities { get; init; }
    public int? StarRating { get; init; }
}
```

Design note: one shape, nullable extension fields — not two DTOs merged downstream. This is what lets a third provider (full detail, partial detail, or something in between) slot in without new branching in the aggregation layer.

### 1.5 `DocumentType` (enum)

```csharp
public enum DocumentType
{
    Passport,
    NationalId
}
```

### 1.6 `Reservation`

```csharp
public record Reservation
{
    public required string ReferenceNumber { get; init; }  // e.g. "SKR-7F3A9C"
    public required string GuestName { get; init; }
    public required DocumentType DocumentType { get; init; }
    public required string DocumentNumber { get; init; }
    public required string OfferId { get; init; }
    public required string ProviderName { get; init; }
    public required string Destination { get; init; }
    public required DateOnly CheckIn { get; init; }
    public required DateOnly CheckOut { get; init; }
    public required RoomType RoomType { get; init; }
    public required decimal TotalPrice { get; init; }
    public required CancellationPolicy CancellationPolicy { get; init; }
    public required DateTimeOffset CreatedAtUtc { get; init; }
}
```

Reservation stores a snapshot of the offer (price, policy, room type) at booking time rather than a live reference back to provider search results — search results aren't persisted between calls, so this is the only way `GET /hotels/reservation/{reference}` can return consistent data later.

### 1.7 Destination Classification

Static, server-owned lookup — single source of truth referenced by both server-side validation and exposed to the frontend for pre-submit UX (`GET /hotels/destinations`).

| City | Classification |
|---|---|
| London | International |
| New York | International |
| Tokyo | International |
| Paris | International |
| Dubai | International |
| Mumbai | Domestic |
| Jaipur | Domestic |

(7 seeded — exceeds the "at least 2 domestic and 3 international" minimum; exact city names may be adjusted during implementation but the domestic/international split and count must not drop below the minimum, and the frontend must consume this list live rather than hardcoding a copy.)

**Rule:** International destination → `DocumentType.Passport` required. Domestic destination → either `DocumentType.NationalId` or `DocumentType.Passport` accepted (assumption: a passport is always valid ID regardless of destination; only a National ID against an international destination is rejected).

---

## 2. Provider Contract

### 2.1 `IHotelProvider`

```csharp
public interface IHotelProvider
{
    string ProviderName { get; }

    Task<IReadOnlyList<NormalizedRoomOffer>> SearchAsync(
        HotelSearchCriteria criteria,
        CancellationToken ct = default);
}

public record HotelSearchCriteria(
    string Destination,
    DateOnly CheckIn,
    DateOnly CheckOut,
    RoomType? RoomType // null = no filter
);
```

Contract rules each implementation must follow:
- Returns **only available** offers — a provider that models unavailability internally (BudgetNests) filters before returning; `IHotelProvider` never leaks an "available" flag outward. This keeps the aggregation layer provider-agnostic.
- `TotalPrice` is computed by the provider implementation (or a shared helper) as `PerNightRate * nights`, where `nights = (CheckOut - CheckIn).Days`.
- Must be deterministic: given the same `HotelSearchCriteria`, returns the same result set every call. No `Random`, no wall-clock-dependent branching.
- Must not throw on a "no results" case — returns an empty list.
- A provider outage/error (simulated, if implemented) should not crash the whole search — the aggregation layer catches per-provider exceptions and proceeds with whatever succeeded (documented as a resilience assumption in README, not necessarily deeply tested).

### 2.2 Registration

```csharp
builder.Services.AddSingleton<IHotelProvider, PremierStaysProvider>();
builder.Services.AddSingleton<IHotelProvider, BudgetNestsProvider>();
// A third provider is added with exactly one line here — no other file changes.
```

Consumers (the search endpoint/service) resolve `IEnumerable<IHotelProvider>` and fan out with `Task.WhenAll`, never referencing a concrete provider type.

### 2.3 PremierStays stub — response shape (raw, pre-normalization)

PascalCase JSON, full detail, always available:

```json
{
  "RoomOfferId": "PS-4021",
  "RoomType": "Deluxe",
  "RatePerNight": 142.50,
  "CancellationPolicy": "FreeCancellation",
  "Amenities": ["WiFi", "Breakfast", "Pool"],
  "StarRating": 4
}
```

Mapping: `CancellationPolicy: "FreeCancellation"` → `CancellationPolicyType.FreeCancellation`, cutoff 48h. Any other string → `NonRefundable`.

### 2.4 BudgetNests stub — response shape (raw, pre-normalization)

snake_case JSON, minimal detail, may be unavailable:

```json
{
  "offer_id": "BN-1187",
  "room_type": "standard",
  "rate_per_night": 78.00,
  "policy": "flexible",
  "available": true
}
```

Mapping: `available: false` → excluded before returning from `SearchAsync`. `policy: "flexible"` → `CancellationPolicyType.Flexible`, cutoff 24h; anything else → `NonRefundable`. `room_type` is lowercase and must be normalized case-insensitively to `RoomType` enum.

### 2.5 Seed data determinism (required scenarios per provider)

Each stub's fixture data (keyed by destination, or simply static across all searches for simplicity, filtered by `RoomType` if provided) must collectively cover:
- At least one offer per `RoomType` (Standard, Deluxe, Suite)
- At least one `NonRefundable` offer
- At least one `FreeCancellation`/`Flexible` offer
- BudgetNests: at least one seeded offer with `available: false` (proves filtering works)
- Distinct rates across offers (proves sort-by-total-price is meaningfully tested)

---

## 3. API Contract

All error responses use a consistent shape:

```json
{
  "error": "ValidationError",
  "message": "checkOut must be after checkIn",
  "details": null
}
```

### 3.1 `GET /hotels/search`

Query params: `destination` (string, required), `checkIn` (date, ISO 8601, required), `checkOut` (date, ISO 8601, required), `roomType` (string, optional — Standard|Deluxe|Suite, case-insensitive).

| Condition | Response |
|---|---|
| `destination`, `checkIn`, or `checkOut` missing | `400` |
| `checkOut` not after `checkIn` | `400` |
| `roomType` present but unrecognized | `400` |
| Success | `200` + `NormalizedRoomOffer[]` sorted by `TotalPrice` ascending |
| No results (all filtered / no matches) | `200` + `[]` (not 404 — empty result set is a valid state) |

Response body: array of `NormalizedRoomOffer` (as JSON, camelCase).

### 3.2 `POST /hotels/reserve`

Request body:

```json
{
  "offerId": "PS-4021",
  "providerName": "PremierStays",
  "destination": "London",
  "checkIn": "2026-09-10",
  "checkOut": "2026-09-13",
  "roomType": "Deluxe",
  "totalPrice": 427.50,
  "cancellationPolicy": { "type": "FreeCancellation", "cutoffHoursBeforeCheckIn": 48 },
  "guestName": "Jane Doe",
  "documentType": "NationalId",
  "documentNumber": "N1234567"
}
```

> Note: since search results aren't server-persisted between calls, the client round-trips the offer snapshot it received from `/hotels/search` back to `/hotels/reserve`. This is documented as a deliberate simplification given the "no persistence" scope constraint (see reflection.md for what a production version would do instead — e.g. signed/opaque offer tokens).

| Condition | Response |
|---|---|
| Missing required field | `400` |
| Document/destination mismatch (International + NationalId) | `422` with clear message, e.g. `"Passport is required for international destination: London"` |
| Valid | `201` + `Reservation` (including generated `referenceNumber`) |

### 3.3 `GET /hotels/reservation/{reference}`

| Condition | Response |
|---|---|
| Reference exists | `200` + `Reservation` |
| Reference not found | `404` |

### 3.4 `GET /hotels/destinations`

Not in the original brief, added to keep client/server validation from drifting (§1.7).

Response: `200` + 

```json
{
  "domestic": ["Mumbai", "Jaipur"],
  "international": ["London", "New York", "Tokyo", "Paris", "Dubai"]
}
```

Frontend fetches this once on load for client-side pre-submit validation; server remains the enforcement authority regardless.

---

## 4. Frontend (React + JavaScript)

Plain React (Create React App or Vite), JavaScript, no state library beyond React state/context (no persistence needed, no auth).

### 4.1 Views / states

1. **Search** — destination (text or select, populated from `/hotels/destinations`), check-in date, check-out date, optional room type select. Client-side: `checkOut > checkIn` required before submit.
2. **Results** — table/list: provider badge, room type, per-night rate, total price, cancellation policy (human-readable, e.g. "Free cancellation until 48h before check-in"). Sortable by total price (asc/desc toggle). Explicit **empty state** ("No rooms available for these dates") and **error state** (search failed / 400 from server, show message).
3. **Reservation form** — guest name, document type (select: Passport / National ID), document number. Client-side pre-check: if destination is international and documentType is NationalId, show inline warning before submit (does not block optimistic UX entirely, but server is final authority — 422 handled and displayed if user bypasses).
4. **Confirmation** — reference number, provider, room type, total price, cancellation policy. 

### 4.2 Component sketch

```
src/
  api/hotelApi.js        # fetch wrappers: searchHotels, reserve, getReservation, getDestinations
  components/
    SearchForm.jsx
    ResultsList.jsx
    ResultCard.jsx
    ReservationForm.jsx
    ConfirmationView.jsx
  App.jsx                 # holds top-level state machine: search -> results -> reserve -> confirmation
```

State machine in `App.jsx` (simple `useState` view enum is sufficient — no router required for a single-flow demo, though a router MAY be added if preferred): `idle → searching → results(| empty | error) → reserving → confirmed`.

---

## 5. Assumptions

- A Passport is accepted as valid ID for both domestic and international destinations; a National ID is rejected only for international destinations.
- `TotalPrice` = `PerNightRate × nights`, no taxes/fees modeled.
- Reservation storage is in-memory (`ConcurrentDictionary<string, Reservation>`) and resets on API restart — acceptable per "no persistence" scope.
- Reference numbers are generated server-side (e.g. `SKR-` + 6 random alphanumeric chars), uniqueness enforced by regeneration-on-collision (collision astronomically unlikely at demo scale but guarded anyway).
- Since offers aren't persisted between search and reserve, the client is trusted to echo back the offer snapshot; the server does not re-derive price from a provider on reserve. This is called out as a known simplification, not an oversight.
- `/hotels/destinations` is an addition beyond the brief's two endpoints, justified by the "validate both client-side and server-side" requirement needing one source of truth.

## 6. Non-Functional / Delivery

- Runs fully offline: no outbound network calls at runtime (stub providers are in-process, no HTTP).
- No secrets, no auth, no real credentials anywhere in the repo.
- Third-provider extensibility is proven by the shape of `IHotelProvider` + one-line DI registration — no core-flow changes required.
