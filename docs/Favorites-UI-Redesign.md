# Favourites page redesign

The page is `/Favourite`. The product spells it "Favourites"; the screenshot folder uses `favorites`.

## Before

![Old favourites page](screenshots/favorites/favorites-before-redesign.png)

- A saved post could not be opened, and its author was not a link.
- There was no way to remove a favourite from the page itself.
- Cards showed no likes, comments or saved date.
- Text-only posts requested an empty image path, which returned a 404.
- Two JavaScript exceptions were thrown on load (`post.js`, `PostActions.js`).
- *Add Friend* in the side column did nothing, because its script was not loaded on this page.

## After

![Favourites on desktop](screenshots/favorites/favorites-desktop.png)

- Each card shows the author (linked to the profile), post age, a text preview, the photo if there is one, like and comment counts, and when it was saved.
- **View post**, or a click on the card body, opens the same post dialog as the feed.
- The bookmark removes the post. The card disappears, the counter updates, and the empty state appears after the last one.
- If the request fails, the card comes back.
- Text direction follows the content, so Arabic previews read right to left.
- A photo whose file is missing shows "Image unavailable" instead of a broken icon.
- On phones the photo moves under the text at full width.

| Several cards | Mobile (390 px) |
|---|---|
| <img src="screenshots/favorites/favorites-multiple-cards.png" width="460" alt="Several favourite cards"> | <img src="screenshots/favorites/favorites-mobile.png" width="240" alt="Favourites on a phone"> |

![Post dialog opened from a card](screenshots/favorites/favorites-open-post.png)

![Empty state](screenshots/favorites/favorites-empty-state.png)

## Files changed

| File | Change |
|---|---|
| `Circle.Web/Views/Favourite/Index.cshtml` | Loads the post dialog, antiforgery token, `friendship.js` and `favourites.js` |
| `Circle.Web/Views/Shared/_FavouritePosts.cshtml` | Heading, saved counter, empty state |
| `Circle.Web/Views/Shared/_FavouritePostCard.cshtml` | New card markup |
| `Circle.Web/wwwroot/js/favourites.js` | New. Removal, counter, empty state and messages |
| `Circle.Web/wwwroot/css/site.css`, `responsive.css` | `.fav-*` styles replace `.saved-post-card` |
| `Circle.Web/wwwroot/js/post.js`, `PostActions.js` | Stop early on pages without the create-post dialog. This also removes the same errors on Friends, profile and access-denied pages |
| `Circle.Web/Views/Shared/_Layout.cshtml` | Version query on those two scripts, so browsers do not keep the old copy |
| `Wegoo.Domain/Entities/NessessaryVM/PostFavouriteCreationVM.cs` | `LikesCount`, `CommentsCount` |
| `Wegoo.Infrastructure/Services/PostService.cs` | Reads the two counts; private-post filter (below) |

## Behaviour

**Unchanged:** the toggle endpoint, the notification to the author, the database schema, and the rules that leave out deleted posts and posts at the report threshold.

**Changed:** if an owner makes a post private after someone else saved it, that person no longer sees it here. This matches the feed. The favourite row is kept, so the post returns if it is made public again. No existing favourite was affected.

## Testing

Checked in headless Chrome against the running application on 23 December 2026. See the [testing report](Testing-Report.md#favourites).
