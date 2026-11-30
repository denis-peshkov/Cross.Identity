[![License](https://img.shields.io/badge/license-RPL%201.5-blue)](LICENSE.md)
[![GitHub Release Date](https://img.shields.io/github/release-date/denis-peshkov/Cross.Identity?label=released)](https://github.com/denis-peshkov/Cross.Identity/releases)
[![NuGetVersion](https://img.shields.io/nuget/v/Cross.Identity.svg)](https://nuget.org/packages/Cross.Identity/)
[![NugetDownloads](https://img.shields.io/nuget/dt/Cross.Identity.svg)](https://nuget.org/packages/Cross.Identity/)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=Cross.Identity&metric=coverage)](https://sonarcloud.io/summary/new_code?id=Cross.Identity)
[![issues](https://img.shields.io/github/issues/denis-peshkov/Cross.Identity)](https://github.com/denis-peshkov/Cross.Identity/issues)
[![.NET PR](https://github.com/denis-peshkov/Cross.Identity/actions/workflows/dotnet.yml/badge.svg?event=pull_request)](https://github.com/denis-peshkov/Cross.Identity/actions/workflows/dotnet.yml)

![Size](https://img.shields.io/github/repo-size/denis-peshkov/Cross.Identity)
[![GitHub contributors](https://img.shields.io/github/contributors/denis-peshkov/Cross.Identity)](https://github.com/denis-peshkov/Cross.Identity/contributors)
[![GitHub commits since latest release (by date)](https://img.shields.io/github/commits-since/denis-peshkov/Cross.Identity/latest?label=new+commits)](https://github.com/denis-peshkov/Cross.Identity/commits/master)
![Activity](https://img.shields.io/github/commit-activity/w/denis-peshkov/Cross.Identity)
![Activity](https://img.shields.io/github/commit-activity/m/denis-peshkov/Cross.Identity)
![Activity](https://img.shields.io/github/commit-activity/y/denis-peshkov/Cross.Identity)

![TFM](https://img.shields.io/badge/TFM-net8.0%20%7C%20net9.0%20%7C%20net10.0-512BD4)

# Cross.Identity

A .NET identity and authentication library: configurable scenarios (registration, sign-in, password recovery, token issuance and refresh), JWT, Argon2, email/SMS verification, and a process engine with JSON-defined flows.

## Features

- **Process Engine** — runs scenarios (flows) from JSON definitions with sequential steps.
- **Flows** — registration, password/code sign-in, forgot password, token, refresh token, get user, request and verify codes (email/SMS), secondary email/phone add (`CommunicationEndpointAdd` / `CommunicationEndpointSetVerified` via `AddAsync` + `SetVerifiedAsync`).
- **JWT** — issue and validate access/refresh tokens, configurable claims and lifetimes.
- **Security** — password hashing (Argon2), one-time codes; phone number inputs must be E.164 (e.g. `+15551234567`).
- **Channels** — email and SMS (code delivery via Cross.Messaging).
- **SMS OTP templates** — short `verify-sms` / `reset-sms`; email keeps full `verify` / `reset`.
- **External OAuth** — Google, Microsoft, GitHub, Facebook, Apple Sign In; OAuth state in the database (`auth.ExternalLoginStates`), multi-instance without sticky sessions. `CallbackUrl` → SPA (`/auth/external-login-callback`); Apple `form_post` requires `FormCallbackUrl` → API (`/api/v1/Identity/ExternalLogin/OAuthReturn`). Link conflict while signed in → one-time `mergeToken` (`auth.AccountMergePendings`) via `ConflictException` / HTTP 409 + `main.ExternalLoginMerge`. Unlink may drop a non-preferred secondary provider email endpoint; overview exposes `CanUnlink`. Lean connected avatars: inject `IExternalLoginProfileImages` and call `GetConnectedAsync` (host must authorize `userAccountId`; see Sample.Api and [`FLOWS.md`](Cross.Identity/FLOWS.md)).
- **Forms** — declarative field definitions and validation rules (equal, requiredIf, atLeastOneRequired, etc.).
- **Licensing (JWT)** — production hosts must set `CrossIdentity:LicenseKey` (Peshkov JWT); missing key is allowed in development/testing (logged, flows not blocked). Validated on `IFlowExecutor.ExecuteAsync` (see table below).

## Phone numbers (E.164)

Cross.Identity accepts **only** E.164 phone numbers, for example `+15551234567`.

- Gate: `collectForm` fields with `"type": "PhoneNumber"` — validated via `PhoneE164.IsValid` and stored with `PhoneE164.Require`.
- Downstream (`UserService`, lookups, OTP) **trust** the bag value and do not re-validate/normalize.

### Host helper: `PhoneE164`

Use when the host fills the bag **without** going through `collectForm` (or before it):

- **File:** [`Cross.Identity/Helpers/PhoneE164.cs`](Cross.Identity/Helpers/PhoneE164.cs)
- **Namespace:** `Cross.Identity.Services.Crypto`

| Method | Role |
|---|---|
| `IsValid` / `Require` | Check or enforce already-E.164 |
| `Normalize` / `NormalizeOrThrow` / `Ensure` | Convert national / free-form input to E.164 |

```csharp
using Cross.Identity.Services.Crypto;

var phoneNumber = PhoneE164.Ensure(dto.PhoneNumber, defaultRegion: "RU");
bag["PhoneNumber"] = phoneNumber;
```

No DI registration is required.

## Host-supplied client context (`HostSuppliedClientContext`)

The host Web API sets optional `collectForm.IpAddress`, `UserAgent`, and `DeviceFingerprint` from **server-side** metadata before calling the library ([`HostSuppliedClientContext`](../Cross.Identity/ProcessEngine/Core/HostSuppliedClientContext.cs)). On refresh, the library compares them with `Created*` captured when the session started (family anchor). Use the **same host-derived sources** on login and every refresh. Details: [`FLOWS.md`](Cross.Identity/FLOWS.md) — Host-supplied client context.

```csharp
using Cross.Identity.ProcessEngine.Core;

var bag = new Dictionary<string, object?> { /* credentials, tokens, … */ };

bag["collectForm.IpAddress"] = httpContext.Connection.RemoteIpAddress?.ToString();
bag["collectForm.UserAgent"] = httpContext.Request.Headers.UserAgent.ToString();
bag["collectForm.DeviceFingerprint"] = deviceFingerprintFromHost; // optional

await flowExecutor.ExecuteAsync(bag, "main", FlowOperationEnum.Token, ct);
```

## Repository structure

```
Cross.Identity.slnx
├── Cross.Identity/                     # NuGet library
│   ├── Dtos/                           #
│   ├── Entities/, Infrastructure/      # EF Core (users, tokens, verifications, external login)
│   ├── Enums/                          #
│   ├── Extensions/                     #
│   ├── Helpers/                        # PhoneE164
│   ├── Licensing/                      # Peshkov JWT license (Accessor, Validator, ProductInfo)
│   ├── Services/                       # User, Code, JwtToken; Crypto/, ExternalOAuth/
│   ├── Options/                        # AuthenticationOptions, IdentityServiceConfiguration
│   ├── ProcessEngine/
│   │   ├── Core/                       # Bag, StepRegistry, ProcessLoader, Forms/validation
│   │   ├── Definitions/                # Flows/*.json, Templates/, Providers/
│   │   └── Steps/, Factories/          # Steps and their DI factories
│   ├── FlowExecutor.cs, IFlowExecutor.cs
│   ├── FLOWS.md                        # Flow and step documentation
│   └── config.nuspec
├── Cross.Identity.Tests/               # NUnit (unit + integration)
├── Sample.Api/                         # Minimal API example (ASP.NET Core)
├── .cursor/triage/docs/                # Automated triage reports (.data/, ci-report-*.md)
├── .github/workflows/                  # dotnet.yml, triage.yml
├── Infrastructure/Scripts/             # DbUp DDL: SqlServer / PostgreSQL / MySQL (see Scripts README)
├── RefreshToken.md
├── CONTRIBUTING.md
├── LICENSE.md
└── README.md
```

## Usage

1. **Register Cross.Identity, Pepper, and `IdentityContext`** in the host application.

   Prefer the overload that configures EF once — it registers **`IDbContextFactory<IdentityContext>`** and scoped **`IdentityContext`** with the same options (factory is required so OAuth link-conflict mint can persist outside an ambient host transaction):

```csharp
// Required for password hash/verify — do not skip.
services.AddPepperOptions<EnvProviderOptions, EnvProviderOptionsValidator>(configuration);
services.TryAddScoped<IPepperVaultProvider, EnvPepperProvider>();

services.AddCrossIdentity(configuration, options =>
    options
        // SQL Server:
        .UseSqlServer(connectionString)
        // PostgreSQL: .UseNpgsql(connectionString)
        // MySQL:      .UseMySql(connectionString, ServerVersion.AutoDetect(connectionString))
        // Test:       .UseInMemoryDatabase("…")
        );
// Registers: IdentityContext + IDbContextFactory, IFlowExecutor, StepRegistry, all IStepFactory,
// UserService, CodeService, JwtTokenService, LicenseAccessor, LicenseValidator, ILicenseProductInfo,
// definition providers (files + embedded), forms, etc.
```

   The parameterless-DbContext overload `AddCrossIdentity(configuration)` still does **not** register `DbContext` — use it with pooled / custom registration (`AddDbContextPool` / `AddPooledDbContextFactory` + scoped context), keeping factory and scoped options aligned.

   `IdentityContext` rotates `ConcurrencyStamp` on tracked insert/update inside `SaveChanges` / `SaveChangesAsync` for all `IHasConcurrencyStamp` entities. Hosts do **not** need to call `AddInterceptors`.

   Apply the matching DDL under [`Infrastructure/Scripts`](Infrastructure/Scripts/README.md) (`SqlServer`, `PostgreSQL`, or `MySQL`). The EF model has no provider-specific column types; the host owns the database package and migrations.

   Note: bulk `ExecuteUpdateAsync` / `ExecuteDeleteAsync` bypass `SaveChanges` and automatic `ConcurrencyStamp` rotation. Prefer tracked `SaveChanges`. If you must use bulk APIs: filter by the **original** stamp, treat **0 affected rows** as a concurrency conflict, and assign a **new** stamp only in `ExecuteUpdateAsync` (`SetProperty`). `ExecuteDeleteAsync` has no SET — put the stamp only in the WHERE.

**Required host config:**
- **`Pepper`** (real pepper values + host-registered `IPepperVaultProvider`) — **always required** for password hash/verify (Register / Token / ChangePassword / ResetPassword). Do **not** omit it.
- **`CrossIdentity:LicenseKey`** — **required in production** (Peshkov JWT; non-empty key). Missing/invalid key is allowed in development and testing: `LicenseValidator` logs `LogCritical` and does **not** block the flow. Obtain a key at [peshkov.biz](https://peshkov.biz) (or `CrossIdentity__LicenseKey` env).

```json
{
  "CrossIdentity": {
    "LicenseKey": "<license key here>"
  },
  "Pepper": {
    "Provider": "Env",
    "Ttl": "00:10:00",
    "ProviderOptions": {
      "Current": 1,
      "Peppers": {
        "1": "<pepper value here>"
      }
    }
  }
}
```

License validation runs on calls to `IFlowExecutor.ExecuteAsync` (`LicenseAccessor` parse + `LicenseValidator` policy). Soft-fail: flows still run; production hosts must configure a valid key.

| Scenario | Result |
|---|---|
| Key not set (`null`) | `LogCritical` (`LicenseValidator` — unconfigured) |
| Empty / malformed / invalid JWT | `LogError` (`LicenseAccessor.ValidateKey`) then `LogCritical` (`LicenseValidator` — unconfigured) |
| Expired / wrong product type | `LogError` + `LogCritical` (`LicenseValidator`) |
| Valid key | `LogInformation` with edition and expiration date |

3. **Authorize user-scoped flows in the host.** Flows such as `CommunicationEndpoints*`, `CommunicationEndpointAdd` / `CommunicationEndpointSetVerified`, `ChangeAccountEmail`, `ExternalLogin` (link), `ExternalLoginUnlink`, `ExternalLoginGetAll`, `ExternalLoginMerge`, and `LogoutAll` take `UserAccountId` — the host must ensure the caller may act as that account before `ExecuteAsync`. `Logout` takes access-token `Jti` and `RefreshToken` takes refresh-token `Jti` (the host validates the client token and extracts `jti`). Details: [`FLOWS.md`](Cross.Identity/FLOWS.md). `Token` still accepts credentials or a code in the payload.

4. **Running a scenario** — in a controller or minimal API, pass the request body as a dictionary and call:

```csharp
var result = await _flowExecutor.ExecuteAsync(
    input: requestBodyAsDictionary,
    flow: "main",
    operation: FlowOperationEnum.Token,
    cancellationToken);
// result.Data — dictionary of fields from the collectResult step (e.g. access_token, refresh_token, LastCode).
```

5. **Flow definitions** — JSON in `ProcessEngine/Definitions/Flows/` (and optionally from the file system). File names: `{flow}.{Operation}.json` (e.g. `main.Token.json`, `main.Register.json`). See [FLOWS.md](Cross.Identity/FLOWS.md) for detailed flow and step documentation.

## Dependencies (NuGet)

- Cross.ErrorHandlers
- Cross.Headers
- Cross.Messaging
- Cross.PepperVault
- Konscious.Security.Cryptography.Argon2
- Microsoft.EntityFrameworkCore (+ InMemory, Relational)
- Microsoft.Extensions.Http
- Microsoft.IdentityModel.JsonWebTokens
- libphonenumber-csharp

## Build and tests

```bash
dotnet build
dotnet test
```

## Tests

Canonical rules (naming, AAA, categories, layout, run commands): [`.cursor/rules/300-testing-dotnet.mdc`](.cursor/rules/300-testing-dotnet.mdc).

Summary:

- **NUnit** in `Cross.Identity.Tests/`; categories via `TestCategory` (`Unit` / `Integration` / `Functional`).
- **Method names:** `Given[X]_When[Y]_Then[Z]` (async tests end with `Async`).
- **Layout:** `Identity/FlowTests` (integration), `Identity/StepTests` + `StepFactoryTests` (unit), `Services/` (unit or integration).

```bash
dotnet test Cross.Identity.Tests/Cross.Identity.Tests.csproj
dotnet test --filter "Category=Unit"
dotnet test --filter "Category=Integration"
```

## Additional resources

- [Infrastructure/Scripts/README.md](Infrastructure/Scripts/README.md) — DbUp DDL for SQL Server, PostgreSQL, and MySQL (`auth` schema).
- [RefreshToken.md](RefreshToken.md) — access/refresh token lifetimes and rotation recommendations.
- [docs/CHANGELOG.md](docs/CHANGELOG.md) — release history.
- [docs/BREAKING.md](docs/BREAKING.md) — breaking changes for package consumers.
- [docs/TO-DO.md](docs/TO-DO.md) — open backlog and accepted trade-offs.
- [CONTRIBUTING.md](CONTRIBUTING.md) — how to contribute: branches, PRs, tests, code style.
- [LICENSE.md](LICENSE.md) — license.

## Roadmap

- ~~[x] Migrate from System.IdentityModel.Tokens.Jwt to Microsoft.IdentityModel.JsonWebTokens~~
