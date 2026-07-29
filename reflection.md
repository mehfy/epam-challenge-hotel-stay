# Reflection

A few honest notes on what I'd improve if I had more time.

## No persistence

Reservations live in a `ConcurrentDictionary` and disappear on restart. That's fine for a demo, but the moment this needs to survive a deploy or run on more than one instance, it needs a real database. That also opens the door to things I skipped entirely, like listing a guest's past reservations or cancelling one.


## Provider resilience is shallow

The search service catches a provider exception and just drops that provider's results, which satisfies the spec, but there's no retry, no timeout handling, and no way to tell the difference between "provider is slow" and "provider is down." I'd add per-provider timeouts and maybe a circuit breaker if a third real provider were ever wired in, plus actual logging/metrics so a failure is visible instead of silently disappearing from the results.

## Test coverage has a gap I couldn't fully close

I wrote unit tests for the providers and services and integration tests for all four endpoints, but I couldn't always get a clean local `dotnet test` run at every step to double check things end to end. The tests themselves look right on inspection, but I'd want a CI run (GitHub Actions) confirming this on a clean machine before I'd fully trust it.

## Frontend testing is missing entirely

The React side has no automated tests like no component tests, no end-to-end test for the search → reserve → confirmation flow. I only checked it by lint/build and a couple of manual HTTP calls against the API, plus once by having the Chrome extension unavailable, I never actually clicked through it in a browser myself. That's the part I'm least confident about and the first thing I'd fix with more time.

## Reserve isn't idempotent

If a request to `/hotels/reserve` times out and the client retries, right now it just creates a second reservation. A production version would want an idempotency key from the client so a retry doesn't double-book the same offer.

## Smaller things I noticed but left alone

- No rate limiting or abuse protection, since there's no auth to hang it off of.
- No Docker setup, so "clean clone" still depends on the right SDK/Node versions being installed locally rather than one command spinning up both services.
- The frontend has no loading skeletons or pagination for now its fine at this data size, would matter if results ever got large.


