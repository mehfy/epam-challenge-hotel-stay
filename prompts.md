# Prompt Log

This document records the sequence of prompts issued to an AI coding assistant to design and implement this project, along with the rationale behind each one. `spec.md` was treated as the single source of truth throughout — each step was driven by what the spec defined.

## 1. Domain model

> Based on the domain model defined in `spec.md`, generate the corresponding C# classes, records, and enums inside the `HotelStay.Api` project. Ensure the types match the spec exactly like naming, nullability, and required members since the provider implementations, services, and API endpoints will all depend on them.

**Why this prompt:** Establishing the domain model first gives every subsequent piece of work (providers, endpoints, tests) a stable, spec-accurate foundation to build against.

## 2. Provider implementations

> Implement the `IHotelProvider` contract along with the two mock providers, PremierStays and BudgetNests, as specified in `spec.md`. Each provider should map its own raw response shape to the shared `NormalizedRoomOffer` model and satisfy the seed-data requirements in the spec like coverage of every room type and cancellation policy, and at least one unavailable offer for BudgetNests to prove filtering works.

**Why this prompt:** With the domain model in place, the providers supply real, spec-compliant data for the search flow to operate on.

## 3. Health check endpoint

> Add a lightweight health check endpoint to the API so its availability can be verified independently of the domain endpoints.

**Why this prompt:** A liveness endpoint isn't part of the formal API contract but is a standard operational baseline for any service.

## 4. API endpoints and test coverage

> Implement every endpoint defined in the API contract section of `spec.md` like search, reserve, reservation lookup, and destinations including the validation and error handling rules described there. Provide comprehensive unit and integration test coverage for each endpoint and the underlying services.

**Why this prompt:** This is the core deliverable where a fully functional, spec-compliant API whose behavior is verified by automated tests rather than assumed.

## 5. API documentation

> Add OpenAPI/Swagger documentation for all endpoints so the API is self-describing and can be exercised manually through a browser in addition to being called from code.

**Why this prompt:** Discoverable, interactive documentation reduces onboarding friction for anyone consuming the API.

## 6. Frontend implementation

> Build the React frontend described in `spec.md` like the search, results, reservation, and confirmation views and integrate each view to its corresponding API endpoint and implementing the client-side validation rules called out in the spec.

**Why this prompt:** Completes the application end-to-end, giving the API a usable interface rather than leaving it accessible only via direct HTTP calls.

## 7. Setup documentation

> Create a README that documents how to clone this repository and run both the backend and frontend locally, including prerequisites and any required environment configuration.

**Why this prompt:** Clear setup documentation is essential for anyone — a reviewer, a new contributor — evaluating or extending the project from a clean checkout.

## 8. Currency localization

> Update the frontend's currency formatting to display prices in Indian Rupees (INR) instead of US Dollars.

**Why this prompt:** Aligns the displayed pricing with the intended target market.

## 9. UI framework migration

> Migrate the frontend's styling from hand-written CSS to Tailwind CSS, and use the opportunity to refine the overall visual design and consistency of the UI.

**Why this prompt:** A utility-first CSS framework improves consistency and maintainability of the design system compared to ad hoc, hand-rolled stylesheets.

## 10. UI defect fix

> The "Select" button on the room result cards is not consistently aligned across cards of differing content length. Identify the cause and correct the layout.

**Why this prompt:** Visual consistency across list items is a basic quality bar for a production-grade UI.

## 11. README accuracy review

> Review the README for accuracy against the current state of the repository and correct anything that is out of date.

**Why this prompt:** A final verification pass ensures the setup instructions can still be followed exactly as written.

## 12. Repository cleanup

> Remove the `global.json` file from the repository, as it does not pin a valid SDK version and serves no functional purpose.

**Why this prompt:** Removing dead configuration reduces confusion for anyone inspecting the repository's build setup.
