# Testing report

23 December 2026, against the running application at `http://localhost:5555` and the real development database. The solution has no automated test project; these are scripted checks in headless Chrome and over HTTP, compared with the database.

## Build

`dotnet build Wegoo.sln`: **0 errors.** A clean build reports 188 warnings, the same as before this work.

## Results

| Area | Passed |
|---|---:|
| Favourites workflow | 13 / 13 |
| Favourites with full data | 7 / 7 |
| Member sign-in, likes, comments | 10 / 10 |
| Feed, stories, notifications, friends, profile | 10 / 10 |
| Live notification (separate check) | 1 / 1 |
| Administrator | 16 / 16 |
| Moderator | 16 / 16 |

All areas were run on the final code, except the live notification check, which ran before the last small change (missing-photo handling and script versions). The final build logged no server errors.

### Favourites

- Cards match the database; every photo loads; a missing photo shows the placeholder.
- *View post* opens the right post; the author link opens the profile.
- Removing deletes the row, hides the card and updates the counter. Saving again restores it.
- The empty state appears after the last removal and after a reload.
- No sideways scrolling at 390 px or 768 px, and no console errors.

### Member

- A signed-out visitor is sent to the login page; signing in through the form works.
- Like and unlike change the database row.
- A comment is saved and appears without a reload; the author can delete it.
- The member's own story comes first, and the story viewer opens.
- A post with 5 reports is hidden from the feed.
- A comment by another member raised the notification badge in an open page, without a reload.
- Received friend requests, the announcement and the profile page show the expected data.

![Member feed](screenshots/public/home-feed.png)

### Administrator

- Dashboard totals equal direct SQL counts: users, posts, comments, active stories and reported posts.
- Users, search, posts, reports, review, comments, stories, hashtags, announcements, audit log, roles and settings all open with data.
- A banned member cannot sign in; after unbanning, they can.

![Admin dashboard](screenshots/admin/dashboard.png)

### Moderator

- Allowed: dashboard, reports, posts, comments, stories.
- Denied: users, roles, audit log, settings, announcements, hashtags.
- A plain member is denied the whole panel.
- One reported post was deleted and one report was dismissed by the Moderator account. Both appear in the audit log.

![Access denied for a moderator](screenshots/moderator/access-denied.png)

### Registration

New accounts were saved, but each request ended in an error page because outgoing mail was turned off for the test. **The normal registration journey with a confirmation e-mail was not tested.**

## Fixed during testing

- JavaScript errors on pages without the create-post dialog (Friends, profile, access denied).
- *Add Friend* on the Favourites page.

## Known issues

- **The header search box does nothing.** Submitting it reloads the feed with every post.
- Comments have no replies; the database has no field for them.
- The login page asks for notifications while signed out, which logs a harmless 401 in the console.
- Clicking *like* before the page has finished loading opens a bare fragment instead of updating in place.
- The delete icon is shown on every comment, not only on your own.
- Dates in a post dialog appear up to 3 seconds after it opens.
- Feed posts do not set right-to-left direction; Favourites cards do.
- Moderators land on the member feed and open `/Admin` themselves.

## Not tested

Password reset, sign-in with Google, GitHub or Facebook, editing a post, removing a friend, deleting a story, turning on maintenance mode, and browsers other than Chrome.
