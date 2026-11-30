Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `2.20.0` · **ветка:** `release/oauth-profile-images` · **база:** `origin/master` (`v2.19.0`) · **дата:** `2026-11-30`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.Identity/releases/tag/v2.20.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** [`RELEASE-PLAN-2.19.0.md`](RELEASE-PLAN-2.19.0.md)
>
> Дельта: `origin/master...HEAD` — **0** коммитов · WT **8** файлов · **+270 / −1** (+ plan untracked). Open: L2.

**CodeRabbit:**
- не запускался.

**PR:** —

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

---

## Средний (противоречия / баги контрактов)

---

## Низкий (техдолг / несогласованности)

### L52. README silent on `IExternalLoginProfileImages`
⬜ README External OAuth / host DI section does not mention the lean avatar read API. Short bullet or DI note: host must authorize `userAccountId`; full overview stays on ExternalLoginGetAll.

### L53. Two DTO types in one file
⬜ `ExternalLoginProfileImagesDto.cs` also defines `ExternalProfileImageDto`. Project preference: one type per file — split if keeping both public.

---

## Принято (осознанный trade-off)

- Lean `GetConnectedAsync`: connected avatars only (`AvatarUrl ?? ProfileUrl`); no catalog merge / `CanUnlink` / account email (always null on this path).
- Host authorizes `userAccountId` before call (same trust model as other user-scoped APIs).
- Additive public API — not consumer-breaking (no BREAKING section).

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ #H67 `IExternalLoginProfileImages` lean GetConnected | EF AsNoTracking; empty UserAccountId → ValidationException |
| ✅ #M156 DI `TryAddScoped` registration | `AddExternalLogin` registers profile-images service |
| ✅ #M157 Profile-images unit tests | Avatar / ProfileUrl fallback / empty / unknown / empty id |
| ✅ #L54 CHANGELOG 2.20.0 | Consumer notes for new lean API |

---

## Что в библиотеке уже нормально

- Full provider overview / unlink rules remain on `IExternalLoginService.GetAllAsync` + ExternalLoginGetAll flow.
- No DDL / seed changes.

---

## Приоритет фиксов

1. L52 — README mention `IExternalLoginProfileImages`.
2. L53 — split `ExternalProfileImageDto` into its own file (optional polish).
3. Кросс-версионный backlog — [`TO-DO.md`](TO-DO.md).
