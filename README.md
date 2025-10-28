# Submission

## Getting started

- To build, run: `dotnet build`
- To run, run: `dotnet run`
- To test, run: `dotnet test`
  - Running tests require the bank simulator to be running and exposed on port 8080 (see "Testing Environment" section in assumptions below)

## Project structure

```
src/
    PaymentGateway.Api - a ASP.NET Core Web API implementing payment processing and retrieval
test/
    PaymentGateway.Api.Tests - an xUnit test project to test API and utility logic provided by PaymentGateway.Api
imposters/ - contains the bank simulator configuration. Don't change this

.editorconfig - don't change this. It ensures a consistent set of rules for submissions when reformatting code
docker-compose.yml - configures the bank simulator
PaymentGateway.sln
```

## Design Considerations

- Security: Full card number and CVV are only processed transiently within the API and the bank client. They are not stored in the repository or exposed in the API responses.

- Architecture: The application is built with decoupled layers:

  - The Controller: handles HTTP requests, status codes, and validation.

  - The Service: orchestrates the core business logic.

  - The Bank Client: manages API interaction with external endpoints and maps responses to internally controlled data structures.

- Testing Strategy:

  - Utility logic: pure functions were extracted and tested independently where appropriate.

  - API testing: depends on the bank simulator to test end-to-end behavior, which avoided duplicating the simulator's logic in mocks and provides value through testing integration.

  - Scope: I opted to test failure and edge cases thoroughly in narrow unit tests, and use the API tests to cover integration via the payments service orchestration logic.

# Assumptions

- Data Structure: The structure of the in-memory repository does not critically impact functionality. A hash map might be a better choice since we consistently query by ID, but for simplicity the provided data structure was kept in place.

- Testing Environment: The environment is assumed to be running alongside the bank simulator to facilitate API testing. It would be preferable if the pure unit tests and the API-dependent tests were run using different CLI commands (rather than just a single `dotnet test`) to clearly separate tests that have no external dependencies.

- Card Expiry: The expiry date is defined as to have expired on midnight of the first day of the month specified. The application handles and rejects expired card requests before sending them to the bank for processing. Perhaps in reality, the bank has custom handling/error correction for requests with user inputted expired card.
