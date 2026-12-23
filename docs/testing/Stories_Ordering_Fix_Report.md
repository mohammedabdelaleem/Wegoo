# Stories Ordering Fix — Report

## Problem

On the home page the signed-in user's own story card could appear anywhere in the Stories strip (e.g. user5 after user1, user2 …) instead of right after **Add Story**.

## Root cause (verified)

`HomeController.FillHomeVM` builds the strip like this:

```csharp
_unitOfWork.Story.GetQueryable()
    .Where(x => x.CreatedDate >= DateTime.UtcNow.AddHours(-24))
    .Include(x => x.User)
    .AsEnumerable()
    .GroupBy(x => x.UserId)          // groups keep the order in which SQL returned the rows
    .Select(g => new UserStoriesVM { ... })
```

There is no `ORDER BY`, and nothing promotes the current user, so the cards come out in the order SQL Server returns story rows (in practice by story `Id`, i.e. story-creation order). `_Stories.cshtml` rendered `Model` as is. The old `story.js` only put a card next to Add Story when the user **had no card yet**; if they already had one it was replaced *in place* (`existing.replaceWith(...)`), so it stayed in the middle.

The hypothesis from the earlier inspection was therefore correct.

### Reproduced before the fix

The original `_Stories.cshtml` (from `HEAD`) was temporarily restored, rebuilt and tested with the demo stories (created in order admin, user1 … user15):

| Account | Own card position (should be 1) | First cards |
|---|---:|---|
| admin | 1 (only because admin's story was first) | ADD, admin, user1, user2 |
| user1 | **2** | ADD, admin, user1, user2 |
| user5 | **6** | ADD, admin, user1, user2 |
| user10 | **11** | ADD, admin, user1, user2 |
| user15 | **16** | ADD, admin, user1, user2 |

Same result after refresh. The fixed files were then restored from backup and rebuilt.

## Fix (the only application code change)

Files: `Circle.Web/Views/Shared/_Stories.cshtml`, `Circle.Web/wwwroot/js/story.js`. Backend (`HomeController`, `StoryController`) unchanged.

**`_Stories.cshtml`** — order the cards in the Razor view, current user first; `OrderBy` is stable so everyone else keeps their existing order:

```cshtml
@{
    var currentUserId = User.GetUserId();
    var orderedStories = Model
        .OrderBy(vm => vm.UserId == currentUserId ? 0 : 1)
        .ToList();
}
@foreach (var vm in orderedStories) { ... }
```

The user id comes from the authenticated principal (`ClaimsPrincipal.GetUserId()`), nothing is hard-coded. If the user has no active story nothing changes (no card to move).

**`story.js`** (AJAX create) — remove the user's existing card wherever it is, then insert the new card right after Add Story:

```js
$(`.user-story[data-userid='${userId}']`).remove();
$newStory.hide().insertAfter(addStory).fadeIn(300);
```

`.user-story[data-userid]` matches only real user cards (Add Story has no `data-userid`), so there is never a duplicate.

## Verification

### Server-rendered order — all 16 accounts (HTTP, real login form, identity checked against header)

32 / 32 checks passed: for **admin, user1 … user15**, after login and after a refresh, the order is `ADD, <self>, …` with exactly one card for the user and 16 cards in total.

### Real browser (headless Chrome via DevTools protocol, throwaway profile)

The Claude-in-Chrome extension was not connected, so a separate headless Chrome was driven from Node. Sessions were created through the real login form; the password was never typed into the browser.

| Account | After login | After refresh | Friends page → back to Home |
|---|---|---|---|
| admin | ✅ ADD, admin, user1, user2 | ✅ | ✅ |
| user1 | ✅ ADD, user1, admin, user2 | ✅ | ✅ |
| user5 | ✅ ADD, user5, admin, user1 | ✅ | ✅ |
| user10 | ✅ ADD, user10, admin, user1 | ✅ | ✅ |
| user15 | ✅ ADD, user15, admin, user1 | ✅ | ✅ |

**Story creation through the UI** (click Add Story → choose image → Share, i.e. the jQuery AJAX path):

| Account | Before | After AJAX | Duplicates | After reload |
|---|---|---|---|---|
| user1 | pos 1 | pos 1 | none | pos 1, badge "2" |
| user15 | pos 1 | pos 1 | none | pos 1, badge "2" |
| user4 | pos 1 | pos 1 | none | pos 1, badge "2" |

### Edge cases

| Case | Result |
|---|---|
| User has a story | ✅ first after Add Story |
| User has no story | ✅ nothing to move; others keep their order (code path; every target account has a story, so this was not exercised with a live account) |
| User creates a story | ✅ moved/inserted after Add Story, no duplicate |
| Refresh / navigate back | ✅ |
| Log out, another account logs in | ✅ (16 different accounts in sequence) |
| Multiple stories for one user | ✅ one card, badge with the count (after reload — see limitation L4) |
| Expired stories | Not shown (24 h filter in `HomeController`, unchanged) |
| Pagination / filtering | The stories strip has none |

### Screenshots

`docs/testing/screenshots/stories-admin.png`, `stories-user1.png`, `stories-user5.png`, `stories-user10.png`, `stories-user15.png`, `story-created-via-ui-user15.png`.

### Known limitation (pre-existing, not changed)

After an AJAX story upload the card shows only the newest story and loses the "N stories" badge until reload, because `CreateStory` returns a view model with a single story. The previous JS had the same behaviour.
