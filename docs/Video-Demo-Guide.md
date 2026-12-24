# Video demo guide

About 10 minutes. Passwords are not in this document; use your local demo credentials file. **Three wrong passwords lock an account for 5 minutes.**

## Before recording

1. Start the app: `dotnet run --launch-profile http` in `Circle.Web`, then open `http://localhost:5555`.
2. Refresh stories if it is later than 04:44 Egypt time on 24 December 2026. On the development machine, run `node docs/testing/scripts/refresh_stories.mjs` from the repository root while the app is running.
3. Use a window about 1400 px wide at 100% zoom, and press `Ctrl+F5` once.

## Accounts

| Account | Role | Use it for |
|---|---|---|
| `user5@wegoo.com` | Member | Feed, Favourites, friend requests, notifications |
| `mariam.khaled@wegoo.com` | Member | Second browser, for a live notification |
| `user3@wegoo.com` | Moderator | Reports |
| `admin@wegoo.com` | Administrator | Full panel |

## Things to avoid on camera

- **Header search box:** it is not implemented.
- **Trash icon on other people's comments:** it deletes them for real.
- **Registration:** it needs working e-mail settings.
- **Users list and dashboard "New members":** two real, non-demo accounts appear at the top. Search for `salma` first, or blur them when editing.

## 1. Member (about 4 minutes) — `user5`

1. **Sign in.** The feed opens with stories, posts, suggestions and trends.
2. **Stories.** `user 5` comes right after *Add Story*. Open it and move through the images.
3. **Feed.** Stop at Karim Adel's "Friday pizza is back" and Omar Sherif's "Rest day". Like one and add a comment.
4. **Live notification.** In a second browser, comment on a `user5` post as `mariam.khaled`. The bell count goes up without a reload.
5. **Notifications.** Open the bell: comments, stories, likes, and the announcement further down.
6. **Friends › Received Requests.** user 3, Salma Farouk and Mariam Khaled are waiting. Accept one.
7. **Profile.** Open Salma Farouk: 5 posts, friends and followers.

![Feed](screenshots/public/home-feed.png)
![Stories](screenshots/public/story-viewer.png)
![Friend requests](screenshots/public/friend-requests.png)

## 2. Favourites (about 2 minutes) — `user5`

1. Open **Favourites**: 8 saved posts, with and without photos, in English and Arabic.
2. Click **View post** on the forest island photo, then close it.
3. Click a bookmark. The card disappears and the counter drops to 7. Save the post again from the feed.
4. Narrow the window to show the phone layout.

![Favourites](screenshots/favorites/favorites-desktop.png)

## 3. Moderator (about 2 minutes) — `user3`

1. Sign in, then open `/Admin`. The sidebar shows only the allowed pages.
2. **Reports.** Six posts are waiting. "Double your money in 24 hours" has 5 reports, so it is already hidden from the feed.
3. Open "Forget doctors. Hot water with lemon…" and show the two reasons. Delete it or dismiss it.
4. **Posts › Deleted.** The "exam answers" post was removed by this moderator.
5. Open `/Admin/Users` to show *Access Denied*.

![Report review](screenshots/moderator/report-review.png)

## 4. Administrator (about 2 minutes) — `admin`

1. **Dashboard.** Totals, activity chart, top hashtags, recent actions.
2. **Audit log.** The moderator's decision from the previous section is at the top.
3. **Users.** Search `salma` and open the account.
4. **Roles & permissions.** Open Moderator to show its 8 permissions.
5. **Announcements and Settings.** Show them. Leave maintenance mode off.

![Audit log](screenshots/admin/audit-log.png)

## More screenshots

- Member: [login](screenshots/public/login.png), [profile](screenshots/public/profile.png), [post with comments](screenshots/public/post-with-comments.png), [notifications](screenshots/public/notifications.png)
- Moderator: [dashboard](screenshots/moderator/dashboard.png), [reports](screenshots/moderator/reports-queue.png), [deleted posts](screenshots/moderator/deleted-posts.png), [access denied](screenshots/moderator/access-denied.png)
- Administrator: [dashboard](screenshots/admin/dashboard.png), [users](screenshots/admin/user-management.png), [posts](screenshots/admin/content-management.png), [comments](screenshots/admin/comments.png), [stories](screenshots/admin/stories.png), [hashtags](screenshots/admin/hashtags.png), [roles](screenshots/admin/roles.png), [announcements](screenshots/admin/announcements.png), [settings](screenshots/admin/settings.png)

## If something goes wrong

- **Account locked:** wait 5 minutes, or unban it as `admin`.
- **No stories:** run the refresh command above.
- **A report was already handled:** "FREE GIFT CARDS" is a good second example.
