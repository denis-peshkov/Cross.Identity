# Changelog

All notable changes to **Cross.Identity** are documented in this file.

Format: newest release first. English. Consumer-facing breaking changes also live in [`docs/BREAKING.md`](BREAKING.md).
Dates follow [GitHub Releases](https://github.com/denis-peshkov/Cross.Identity/releases) publish time (UTC).

---

## v2.20.0 — 30 Nov 2026

### Library

- New `IExternalLoginProfileImages.GetConnectedAsync` — lean EF read of connected OAuth avatar URLs (`AvatarUrl ?? ProfileUrl`) for host profile UI; registered via `AddCrossIdentity` / external-login DI. Does not merge provider catalog or apply `CanUnlink` rules; `AccountEmail` is left unset (use communication endpoints or ExternalLoginGetAll for email).

### Tests

- `ExternalLoginProfileImagesTests`: avatar / ProfileUrl fallback / empty / unknown user / empty `UserAccountId`.

### Documentation

- XML docs on `IExternalLoginProfileImages` and DTOs; README External OAuth mentions lean `GetConnectedAsync`.

---

## v2.19.0 — 25 Nov 2026

### Library

- OAuth Complete: link mode is determined only by `UserAccountId` in state. A `ReturnUrl` containing `ExternalLogins` (post-login redirect to settings) is treated as sign-in, so anonymous login no longer throws "Authentication is required to link".

### Tests

- ExternalLogins returnUrl without UserAccountId completes as sign-in.

---

## v2.18.0 — 25 Nov 2026

### Library

- OAuth: any non-empty provider email is treated as verified (`EmailVerified = true`) for Google / Microsoft / Apple / Facebook / GitHub. CompleteAsync still rejects providers that return no email.
- Sign-in / registration auto-links only to an existing **verified** same-email account; otherwise creates a new verified account. No legacy re-attach/promote of unverified same-email rows.
- OAuth new-account path leaves `UserName` / `NormalizedUserName` **null** (no longer invents username from email / display name / provider id).

### Tests

- Facebook / Microsoft / Google paths assert verified account email; verified-account auto-link; unverified squat → new verified account.

### Documentation

- `ExternalOAuthProfile.EmailVerified` and FLOWS OAuth notes updated.

---

## v2.17.0 — 25 Nov 2026

### Library

- OAuth `UnlinkAsync`: when the provider has a matching non-preferred email endpoint and the user has more than one email endpoint, remove that endpoint; if `UsersAccounts.Email` matched, retarget to the remaining preferred email (or clear). Preferred / sole email → `ValidationException`. Empty `ProviderEmail` / no endpoint → login-only unlink. Last-login guard unchanged.
- `ExternalLoginProviderItemDto.CanUnlink` on `GetAllAsync` overview (same rules + last-login).

### Tests

- Unlink secondary / preferred / sole email; overview `CanUnlink` true/false.

### Documentation

- `docs/BREAKING.md` From 2.16.0→2.17.0; FLOWS Unlink / GetAll notes.

---

## v2.16.0 — 20 Nov 2026

### Library

- OAuth link/sign-in: synced `ExternalProvider` email communication endpoint is always `IsVerified = true` (linked provider email trusted without OTP). `ExternalOAuthProfile.EmailVerified` still gates new-account `UsersAccounts.EmailVerified` and email-collision / merge rules.

### Tests

- Microsoft Graph / unverified-attestation complete paths assert endpoint `IsVerified` + `ExternalProvider` source.

### Documentation

- `docs/BREAKING.md` From 2.15.0→2.16.0; FLOWS OAuth registration note updated.

---

## v2.15.0 — 19 Nov 2026

### Library

- Stock flows `main.CommunicationEndpointAdd` / `main.CommunicationEndpointSetVerified` (`FlowOperationEnum` **19** / **20**): secondary email/phone with OTP to **that** address (not `ResolveOtpTargetAsync`).
- Public `ICommunicationEndpointService`:
  - **`AddAsync`** — upsert unverified `Manual` endpoint (no OTP).
  - **`SetVerifiedAsync`** — mark that endpoint verified after the caller verified OTP (no OTP check inside the service).
- Conflict if the address is already verified on another account/endpoint; already verified on the same account → `ValidationException` on `AddAsync`.
- **Removed** `ProblemDetailsFactoryExtensions` (`ToValidationProblemDetails` / `ToConflictProblemDetails`) — hosts map ProblemDetails themselves or use ErrorHandlers middleware.

### Tests

- Flow / step / factory / service coverage for add and set-verified.

### Documentation

- `FLOWS.md` / README / `rest-client` samples: `AddAsync` + OTP request, then OTP + `SetVerifiedAsync` confirm.
- `docs/BREAKING.md` From 2.14.0→2.15.0: ProblemDetails helpers removed.

---

## v2.14.0 — 19 Nov 2026

### Library

- OAuth link conflict throws `ConflictException` (`AccountMergeRequired.Create`, sub-code `alreadyLinked`) instead of `ValidationException` → HTTP **409** with `Cross.ErrorHandlers` **≥7.7.0** (optional `ToConflictProblemDetails` for `code` / `mergeToken` / ids / `provider` body).
- Depends on `Cross.ErrorHandlers` **7.7.0** (`ConflictException` → 409; ≤7.6.x mapped it to 400).
- Mint of `auth.AccountMergePendings` runs under `TransactionScopeOption.Suppress` on a **new** `IdentityContext` from `IDbContextFactory<IdentityContext>` (fresh connection) so an ambient host transaction cannot roll back the pending row when the conflict is thrown.
- `AddCrossIdentity(configuration, configureDbContext)` overload registers factory + scoped `IdentityContext` with the same options (preferred host wiring).

### Tests

- Link-conflict + `ToConflictProblemDetails` coverage; validation ProblemDetails 406 unchanged.
- PostgreSQL (Testcontainers + repo DDL) relational regression: ambient outer transaction + `CompleteAsync` link conflict → rollback → merge token still resolves to pending row.

### Documentation

- `docs/BREAKING.md` From 2.13.0→2.14.0; FLOWS / README / Sample.Api updated for 409 / Suppress + `AddCrossIdentity(..., configureDbContext)`.

---

## v2.13.0 — 19 Nov 2026

### Library

- OAuth link conflict → one-time `mergeToken` (`auth.AccountMergePendings`); confirm via `main.ExternalLoginMerge` / `MergeAccountsAsync` (move externals + endpoints, deactivate absorbed, revoke with `ACCOUNT_MERGED`, audit `UserAccountsMerged`).
- `FlowOperationEnum`: explicit ordinals (`Register`…`ChangeAccountEmail` = 0…17 unchanged); `ExternalLoginMerge = 18`.
- `UserAccountEntity.IsActive` no longer defaults to `true` in C# (call sites set explicitly; absorbed merge sets `false`).

### Tests

- `ExternalLoginServiceTests` / `Main_ExternalOAuth_FlowTests`: mint merge token on link conflict; merge happy-path + survivor mismatch + invalid token; multi-provider move; validation/endpoint coverage.
- `ExternalLogin_StepFactoryTests`: `externalLoginMerge` factory wiring.
- Fixtures set `IsActive = true` where entities are constructed without prior default.

### Documentation / DB

- `docs/BREAKING.md` From 2.12.0→2.13.0 (AccountMergePendings scripts + mergeToken failures + `IsActive` default).
- FLOWS / README: `main.ExternalLoginMerge`, link-conflict `mergeToken`, user-scoped auth list.
- DbUp `1_12` / `2_03` `auth_AccountMergePendings` for SqlServer / PostgreSQL / MySQL (`1_12` journals `2_03`; MySQL/PG index idempotent; SqlServer independent table/index/journal guards).
- `Infrastructure/Scripts/README.md` EF mapping row for `auth.AccountMergePendings`.

### Tooling

- `GitVersion.yml` `feature` branch: named `BranchName` capture so `{BranchName}` prerelease label substitutes under GitVersion 6.

---

## v2.12.0 — 17 Nov 2026

### Library

- `Authentication:ExternalLogin:FormCallbackUrl` — required Apple Sign In `redirect_uri` for `response_mode=form_post` (API; Sample `…/api/v1/Identity/ExternalLogin/OAuthReturn`). `CallbackUrl` — SPA for GET providers (Sample `…/auth/external-login-callback`).
- `sendCode` optional `userAccountIdKey`; stock `main.Register` sets `createUser.UserAccountId` so OTP is bound to the just-created account (no re-lookup by email under unverified squat).

### Tests

- `ExternalLoginServiceTests`: Apple initiate/token exchange use `FormCallbackUrl`; empty `FormCallbackUrl` fails even when `CallbackUrl` is set; Apple with only `FormCallbackUrl` succeeds.
- `SendCode_StepTests` / factory: bag `userAccountIdKey` binds OTP user id.

### Documentation

- FLOWS Register / `sendCode` kind: squat + `userAccountIdKey` binding.
- TO-DO Принято + `IUserService` remarks aligned with squat contract.

---

## v2.11.0 — 14 Nov 2026

### Library

- `LockChannelAsEmail=true`: `CreateUserAsync` rejects registration without email (`ValidationException`: Email is required when LockChannelAsEmail is enabled) — no late `sendCode` failure for phone-only Register.

### Tests

- `UserServiceTests`: phone-only vs email+phone under `LockChannelAsEmail`.

### Documentation

- `docs/BREAKING.md` From 2.10.0→2.11.0; `FLOWS.md` Register note; reverse prior “fail at sendCode” trade-off.

---

## v2.10.0 — 14 Nov 2026

### Library

- Rename welcome notification templates `register.*` → `registered.*` (lookup key `registered`; stock Register still sends `verify` OTP).
- Drop unused stock `confirm-email.*` templates (never referenced by stock flows).

### Tests

- `EmbeddedTemplatePlaceholderTests`: assert `registered`; drop `confirm-email` coverage.

### Documentation / sample

- `docs/BREAKING.md` From 2.9.0→2.10.0; Sample.Api drops host `registered.*` overrides (use stock embedded templates).
- README: TFM badge only (prose Supported TFMs section removed as duplicate).
- `FLOWS.md`: document notification template placeholders (brand vs per-step; note `registered` not sent by stock flows yet).

---

## v2.9.0 — 14 Nov 2026

### Library

- Phone validation: replace `PhoneNumbersCore` 1.1.1 with `libphonenumber-csharp` 9.0.43 (current metadata; e.g. RO Digi `+40 799…` now accepted).
- Dependencies: `Cross.Messaging` 2.4.1; Microsoft packages TFM-aligned (EF Core / InMemory / Relational 8.0.34 · 9.0.23 · 10.0.15; `Microsoft.Extensions.Http` 8.0.1 / 9.0.23 / 10.0.15; `Microsoft.IdentityModel.JsonWebTokens` 8.23.0).

### Tests

- `PhoneE164Tests`: assert RO Digi mobile `+40 799…` is valid under the new metadata.
- Test project Microsoft package refs aligned to net8.0 latest stables.

### Documentation / sample

- `docs/BREAKING.md` From 2.8.0→2.9.0; README Supported TFMs (`net8.0` / `net9.0` / `net10.0`); Sample.Api drops unused `PhoneNumbersCore` and bumps net8 Microsoft refs.

---

## v2.8.0 — 13 Nov 2026

### Library

- `SendCodeStep`: SMS channel loads `{Template}-sms` (short OTP body); email keeps `{Template}`; action URL still uses the base template name.
- Stock templates: short `verify-sms` / `reset-sms` (en/ru/de/pl/ua/ro); email locales DE/PL/UA for register / verify / reset / confirm-email / password-changed.

### Tests

- `SendCode_StepTests`: SMS path asserts `verify-sms` compose and never loads email `verify`.

### Documentation / sample

- `docs/SMS-OTP-TEMPLATES.md`; README SMS OTP note; README / CONTRIBUTING clarify required `CrossIdentity:LicenseKey` + PepperVault host wiring.
- Sample.Api: drop `register.ro` / `verify.ro`; add `verify-sms` en/ru stubs.

---

## v2.7.0 — 10 Nov 2026

### Library

- Stock `main.Register`: `Email` / `PhoneNumber` optional with `atLeastOneRequired` (OTP channel); `UserName` optional alias only (not enough alone).
- Form validators: `atLeastOneRequired` / `exactlyOneRequired` now enforced in `UnifiedFormValidatorFactory` (empty = `null` / `""` / whitespace); failures are form-level (`message` only, no input PropertyName).
- `CollectFormStep` and `CreateUserAsync`: treat blank identity strings as absent (`null`).

### Tests

- Coverage for phone-only / blank-identity register paths (`Main_Registration_FlowTests`, validator factory, `UserService`).

### Documentation

- `docs/BREAKING.md` From 2.6.0 → 2.7.0; FLOWS `main.Register` identity rules.

---

## v2.6.0 — 10 Nov 2026

### Library

- External OAuth: **Facebook** provider (Graph API v21 — `email` / `public_profile`); profile fetch without email attestation (`EmailVerified = false`); Graph `/me` sends `appsecret_proof` (HMAC-SHA256 of access token with app secret).
- External OAuth: **Apple Sign In** — authorize with `response_mode=form_post`; profile from token-endpoint `id_token` (`sub` / `email` / `email_verified`); first-auth form_post `user` JSON → `DisplayName`; `ClientSecret` is the Apple client-secret JWT.
- Token exchange now captures optional `id_token` for OIDC providers (`ExternalOAuthTokenResponse`).
- `ExternalLoginCallback` accepts optional `User` (Apple form_post); `externalLoginComplete.userKey` wires it into `CompleteAsync`.
- Apple form_post `user`: ignore valid non-object JSON roots (e.g. `[]`) instead of throwing on `TryGetProperty`.
- External login upsert: do not clear saved `DisplayName` when the provider omits name on a later sign-in (Apple).
- External OAuth: missing provider email fails `CompleteAsync` (`ValidationException`) — no account create/link on `ProviderUserId` alone.
- Package dependency bumps / pin `Cross.Messaging` (library + Sample.Api).

### Tests

- `ExternalLoginService` coverage for Facebook and Apple (initiate, success, missing-email reject / missing-`id_token` / non-object `user` JSON).

### Documentation / sample

- README / CONTRIBUTING list Facebook and Apple; Sample.Api `ExternalLogin:Providers` stubs.
- Sample.Api `GET|POST /oauth/callback` bridge → `main.ExternalLoginCallback` (Apple `form_post` + query providers); FLOWS / `CallbackUrl` docs.

### Database

- Seed `auth.Providers` Facebook (`ProviderId=5`) in `4_01` (greenfield) + `5_01_auth_Providers_Facebook.sql` PostDeployment (existing DBs) for SqlServer / PostgreSQL / MySQL; PostDeployment fails closed if `Scheme=facebook` is owned by a non-Facebook name (MySQL no longer `INSERT IGNORE` on that collision).
- PostgreSQL `5_01_auth_Providers_Facebook`: case-insensitive Facebook `Name` reconcile (merge duplicates, keep `UsersExternalLogins`) before insert.

### CI / tooling

- Breaking-gate / `dotnet.yml` / triage workflow tweaks; release-plan-to-master script touch-ups.
- `check-breaking-gate.sh` fail-closed when `BASE_SHA` / `HEAD_SHA` missing after fetch or `git diff` fails (no silent `doc_changed=0` pass); fetch BASE/`pull/*/head` without `--depth=1` so three-dot diff can resolve a merge-base.
- Cursor rules / triage / `pr-message` skill and label docs refresh on the same branch (mixed release slice).

---

## v2.5.5 — 19 Sep 2026

### CI / release process

- NuGet push uses **OIDC** (`NuGet/login@v1`) instead of long-lived `NUGET_API_KEY` secret; job permission `id-token: write`.

### Documentation

- Backfill finalized plans / CHANGELOG for published tags `v2.5.2`–`v2.5.4`; mark `2.5.1` as `(published / closed)`; TO-DO Id high-water through `L21`.

---

## v2.5.4 — 14 Sep 2026

### Repository tooling

- `release-plan` skill / finalized template: `(published / closed)` vs `(closed)` via `CLOSED_LABEL`; walk «Предыдущий план» chain to upgrade finalized plans when `vX.Y.Z` tag/release exists.

---

## v2.5.3 — 14 Sep 2026

### Repository tooling

- `.cursor/rules/401-markdown.mdc`: apply GFM table rules to `.yaml` / `.yml` (including commented tables); clarify empty-cell guidance.

---

## v2.5.2 — 14 Sep 2026

### Documentation / tooling

- Standardize Markdown table syntax (short separators, one-space cells, pipe bookends) across docs, skills, FLOWS, BREAKING, triage reports, CONTRIBUTING, and README.

---

## v2.5.1 — 14 Sep 2026

### Versioning / CI

- Migrate `GitVersion.yml` to GitVersion **6.x**: root `increment: Patch`; `main` inherits from **release** (Minor) / **hotfix** (Patch) only (not `develop`); ignore digits in branch names; commit-message incrementing disabled.
- CI: GitVersion actions **v4.7.0** / tool **6.8.2**; create/push git tags only for **stable** SemVer (no `-` prerelease); NuGet push limited to `master` / `release/*` / `hotfix/*` / `dev`.
- SonarCloud `projectKey` → `Cross.Identity` (aligned with `projectName`).

### Documentation

- Align closed plan / CHANGELOG / checklist naming with tag **`v2.5.0`** (was mistakenly labeled `2.4.1`).
- `TO-DO` «Принято» bullets: drop SemVer / release numbers from trade-off text (`release-plan` skill rule).

---

## v2.5.0 — 14 Sep 2026

### Library

- Stock `main.Register`: `Password` is optional; `CreateUserAsync` skips hashing blank/whitespace passwords (`PasswordPhc` may be null).

### Tests

- Registration flow / `UserService` coverage for register without password.

### Documentation

- `FLOWS.md` / README: optional Register password; `userAccountIdKey` / 18-flow sync; Notifications described as host config without library defaults.
- Contributor docs: release checklist / Change summary script are maintainer-only (`release-plan` skill); removed from PR template and contributor checklists.

### Repository tooling

- `.cursor/rules/401-markdown.mdc` — GFM table formatting (short separators, one-space cells).
- Release readiness checklist renamed to `docs/RELEASE-PLAN-to-master.md`; Change summary script → `release-plan-to-master.mjs`.

---

## v2.4.0 — 14 Sep 2026

### Library

- Host-supplied language context for notification templates (`HostSuppliedLanguageContext`); OTP / reset-password paths compose messages via `INotificationComposer` + `ISecurityNotifier`.
- `Authentication:Notifications` (`NotificationOptions`) — host-supplied brand placeholders; no built-in library defaults; template placeholder `{{supportEmail}}` (was `{{support}}` typo/alias).
- Embedded register / verify / confirm-email / password-changed templates for `en` / `ru` / `ro` (txt + html); stock flows use `verify` / `reset` / `password-changed`.
- `main.ChangeAccountEmail` flow / `IUserService.ChangeAccountEmailAsync` (host-authorized `UserAccountId`); audit `AccountEmailChanged`.
- License JWT: dotted product-type claims (e.g. `Cross.Identity`) parsed against underscore enum names.
- Package / solution icons renamed to `icon.png` / `icon.svg`.

### Tests

- Coverage for send-code / reset-password / ChangeAccountEmail / placeholders / license; new 2.4 tests use Given/When/Then naming; `NotificationOptions` asserts no built-in brand defaults.

### Documentation

- Version plan `2.4.0` / `TO-DO` backlog sync; `FLOWS.md` / README host-authorize notes for ChangeAccountEmail.

### CI / repo

- SonarCloud project key + name; email templates excluded from duplicate-code detection.
- GitHub issue / PR templates and rulesets aligned to Cross.Identity.
- Sample.Api: `Authentication:Notifications` in `appsettings.json`.

---

## v2.3.0 — 26 Aug 2026

### Library

- **Breaking:** `main.Logout` / `main.RefreshToken` take **`Jti`** (not compact refresh string); `main.LogoutAll` / `main.ChangePassword` take **`UserAccountId`**. Host resolves identity before `ExecuteAsync`.
- **Breaking:** removed unused compact-string APIs on `IJwtTokenService` (validate/revoke-by-string helpers). Kept Guid/`jti`-based rotate / logout paths.
- Stock steps: `RevokeSessionForLogoutAsync`, refresh-by-id rotation, `RevokeAllTokensForUserAsync`.

### Tests

- Logout / LogoutAll / RefreshToken / ChangePassword / VerifyToken flow and step tests updated for Jti / UserAccountId bags.

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 2.2.0 to 2.3.0; `FLOWS.md` lifecycle bags.

See [v2.3.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v2.3.0) ([PR #20](https://github.com/denis-peshkov/Cross.Identity/pull/20)).

---

## v2.2.0 — 25 Aug 2026

### Library

- **Breaking:** user-scoped flows / services no longer take library `RefreshToken` session proof — host authorizes `UserAccountId` before `ExecuteAsync`.
- Affected: communication endpoints get-all / set-preferred; external login link / unlink / get-all. Token lifecycle flows unchanged.
- `EnsureRefreshTokenBelongsToUserAsync` remains an optional host helper (stock user-scoped steps do not call it).

### Tests

- Communication-endpoint and external-login flow / step tests updated for host-authorized `UserAccountId`.

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 2.1.1 to 2.2.0; `FLOWS.md` user-scoped authorization.

See [v2.2.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v2.2.0) ([PR #19](https://github.com/denis-peshkov/Cross.Identity/pull/19)).

---

## v2.1.1 — 24 Aug 2026

### Library

- **Breaking:** `ConcurrencyStamp` rotation moved from `ConcurrencyStampInterceptor` / `OnConfiguring` into `IdentityContext.SaveChanges` / `SaveChangesAsync`; interceptor type **removed**.
- Pooled DbContext (`AddDbContextPool` / `AddPooledDbContextFactory`) supported — host must not re-add the removed interceptor.

### Tests

- IdentityContext pooling / concurrency stamp coverage.

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 2.0.x to 2.1.1; bulk `ExecuteUpdate` / `ExecuteDelete` stamp contract clarified.

See [v2.1.1](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v2.1.1) ([PR #18](https://github.com/denis-peshkov/Cross.Identity/pull/18)).

---

## v2.0.0 — 23 Aug 2026

### Library

- **Breaking:** no ambient `HttpContext` / `IHttpContextAccessor` in the library — hosts pass `HostSuppliedClientContext` (trusted pipeline).
- **Breaking:** session binding (`Created*` on refresh rows), optional `SessionBindingCheckIp`, refresh idle timeout (`LastActivityAt` / `RefreshTokenIdleTimeout`).
- **Breaking:** revoke reason → `RevokedReason`; issue/revoke metadata in `auth.Audits`; filtered uniqueness on verified email/phone; OAuth link only when provider email verified.
- Delivery / OTP channel resolution model; stock flows and communication endpoints; Argon2id/PBKDF2 (+ pepper) password hashing.

### Tests

- Broad flow / step / infrastructure coverage for the 2.0 auth model.

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 1.10.x to 2.0.0; `FLOWS.md` / `MIGRATION.md` consumer guidance.

### Versioning

- `GitVersion.yml` updated for the 2.x line.

See [v2.0.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v2.0.0) ([PR #16](https://github.com/denis-peshkov/Cross.Identity/pull/16)).

---

## v1.10.0 — 6 Aug 2026

### Library

- **Breaking:** `GetClaimValueAsync` → sync `GetClaimValue`; `GenerateIdTokenAsync` → sync `GenerateIdToken`.
- **Breaking:** `ValidateAccessTokenAsync` performs crypto validation (`ValidateTokenAsync`) before DB `jti` lookup; `CancellationToken` required on `IJwtTokenService` async APIs (no `= default`).
- `VerifyToken` AccessToken min length relaxed (see release / BREAKING).

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 1.9.x to 1.10.0; breaking details centralized for NuGet consumers.

See [v1.10.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.10.0) ([PR #15](https://github.com/denis-peshkov/Cross.Identity/pull/15)).

---

## v1.9.0 — 6 Aug 2026

### Library

- Introduced `VerifyToken` flow / operation with integration and unit tests.

See [v1.9.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.9.0) ([PR #13](https://github.com/denis-peshkov/Cross.Identity/pull/13)).

---

## v1.8.0 — 6 Aug 2026

### Library

- Added `ChangePassword` flow with current-password validation.

### Documentation

- Migration guide / PR template notes for `BREAKING:` title prefix.

See [v1.8.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.8.0) ([PR #12](https://github.com/denis-peshkov/Cross.Identity/pull/12)).

---

## v1.7.0 — 5 Aug 2026

### Library

- **Breaking:** external OAuth step types renamed `InitiateExternalLogin` / `CompleteExternalLogin` → `ExternalLoginInitiate` / `ExternalLoginComplete` (operations stay `ExternalLogin` / `ExternalLoginCallback`).

### Tests

- Given-When-Then test naming alignment across Identity test suite.

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 1.6.x to 1.7.0.

See [v1.7.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.7.0) ([PR #11](https://github.com/denis-peshkov/Cross.Identity/pull/11)).

---

## v1.6.0 — 5 Aug 2026

### Library

- **Breaking:** removed `TokenByCode` — OTP exchange via `main.Token` with `{ Email|PhoneNumber, Code }`.

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From 1.5.x to 1.6.0.

See [v1.6.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.6.0) ([PR #10](https://github.com/denis-peshkov/Cross.Identity/pull/10)).

---

## v1.5.0 — 5 Aug 2026

### Library

- **Breaking:** built-in flow id `license` → `main`; operation `GetUser` → `GetUserId`; demo flows `game.*` / `shop.*` / `edoctors.*` removed.
- Ship main identity flows with logout, session revocation, and concurrency stamps ([PR #8](https://github.com/denis-peshkov/Cross.Identity/pull/8)).

### CI / release process

- Harden NuGet tag push auth; pin `undici` 6.28.0 in triage tooling ([PR #9](https://github.com/denis-peshkov/Cross.Identity/pull/9)).

### Documentation

- [`docs/BREAKING.md`](BREAKING.md) § From ≤1.4.x to 1.5.0.

See [v1.5.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.5.0).

---

## v1.4.0 — 17 Jul 2026

### Repository tooling

- Streamline GitHub issue templates (remove `type` attribute from bug / feature definitions).

See [v1.4.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.4.0).

---

## v1.3.0 — 17 Jul 2026

### Versioning

- `GitVersion.yml` branch filters adjusted for standard branches.

### CI / release process

- `dotnet.yml` / `branch-policy.yml` updates (`update-nuspec-action@v2`, expanded branch policies).

See [v1.3.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.3.0) ([PR #7](https://github.com/denis-peshkov/Cross.Identity/pull/7)).

---

## v1.2.0 — 17 Jul 2026

### Repository tooling

- Replace RTK wrapper with generic `gh-wrapper.sh` for GitHub CLI.
- Fix `Sample.Api` path formatting in `Cross.Identity.slnx`.

See [v1.2.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.2.0) ([PR #6](https://github.com/denis-peshkov/Cross.Identity/pull/6)).

---

## v1.1.0 — 17 Jul 2026

### Library

- User registration process and related identity flows ([PR #2](https://github.com/denis-peshkov/Cross.Identity/pull/2)).

### Repository tooling

- GitHub templates and Sample.Api REST client for E2E; merge `dev` → `master` ([PR #5](https://github.com/denis-peshkov/Cross.Identity/pull/5)).

See [v1.1.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.1.0).

---

## v1.0.0 — 17 Jul 2026

### Library

- Initial public NuGet release of **Cross.Identity** (identity flows, JWT services, sample host).

See [v1.0.0](https://github.com/denis-peshkov/Cross.Identity/releases/tag/v1.0.0).

---
