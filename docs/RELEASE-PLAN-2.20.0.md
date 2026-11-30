Ниже — **проблемы внутри библиотеки**, по уровню критичности. Аудит по дельте ветки относительно базовой ветки (обычно `master`).

> **Версия:** `2.20.0` (closed) · **ветка:** `release/oauth-profile-images` · **база:** `origin/master` (`v2.19.0`) · **дата:** `2026-11-30`
>
> **Релиз (если есть):** https://github.com/denis-peshkov/Cross.Identity/releases/tag/v2.20.0
>
> **Легенда:** ⬜ open · ✅ done · 🟨 partial / принято · ❌ blocker
>
> **Предыдущий план:** [`RELEASE-PLAN-2.19.0.md`](RELEASE-PLAN-2.19.0.md)
>
> Дельта: `origin/master...HEAD` — **2** коммита · **9** файлов · **+339 / −2**. Open C/H/M/L пустые.

**CodeRabbit:**
- не запускался.

**PR:** [#39](https://github.com/denis-peshkov/Cross.Identity/pull/39) (Add lean connected OAuth profile image lookup).

---

## Критично (безопасность)

---

## Высокий (логика / licensing / auth model)

---

## Средний (противоречия / баги контрактов)

---

## Низкий (техдолг / несогласованности)

---

## Принято (осознанный trade-off)

- Lean `GetConnectedAsync`: connected avatars only (`AvatarUrl ?? ProfileUrl`); no catalog merge / `CanUnlink` / account email (always null on this path).
- Host authorizes `userAccountId` before call (same trust model as other user-scoped APIs).
- Additive public API — not consumer-breaking (no BREAKING section).
- Consumer docs: CHANGELOG + XML; README External OAuth mentions `IExternalLoginProfileImages.GetConnectedAsync` (no FLOWS stock step).
- `ExternalLoginProfileImagesDto` + `ExternalProfileImageDto` kept in one file (paired public DTOs).

---

## Закрыто (проверено в коде)

| # | Суть |
|---|---|
| ✅ #H67 `IExternalLoginProfileImages` lean GetConnected | EF AsNoTracking; empty UserAccountId → ValidationException |
| ✅ #M156 DI `TryAddScoped` registration | `AddExternalLogin` registers profile-images service |
| ✅ #M157 Profile-images unit tests | Avatar / ProfileUrl fallback / empty / unknown / empty id |
| ✅ #L54 CHANGELOG 2.20.0 | Consumer notes for new lean API |
| ✅ #L52 README External OAuth profile images | README bullet: `IExternalLoginProfileImages.GetConnectedAsync` + host auth |
| ✅ #L53 Two DTO types in one file | Dismissed — keep paired DTOs together |

---

## Что в библиотеке уже нормально

- Full provider overview / unlink rules remain on `IExternalLoginService.GetAllAsync` + ExternalLoginGetAll flow.
- No DDL / seed changes.

---

## Приоритет фиксов

_(пусто — релиз `2.20.0` опубликован; открытый backlog → [`TO-DO.md`](TO-DO.md).)_
