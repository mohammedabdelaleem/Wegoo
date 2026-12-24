# Database population report

SQL Server database `Wegoo`, development machine, 23 December 2026.

## Summary

- All 23 tables were counted and reviewed.
- 17 tables gained rows; 6 were left alone.
- No table was dropped or truncated, no migration was run, and no account, password or existing role was changed.
- Counts below were taken after all testing finished.

![Row counts from SQL Server](screenshots/database/table-row-counts.png)

## Every table

| Table | Purpose | Before | Added | After | Status |
|---|---|---:|---:|---:|---|
| `__EFMigrationsHistory` | EF Core migration log | 6 | 0 | 6 | Skipped: framework table |
| `AspNetRoleClaims` | Permissions per role | 8 | 0 | 8 | Skipped: Moderator already has its 8 permissions |
| `AspNetRoles` | Roles | 3 | 0 | 3 | Skipped: Admin, Member and Moderator exist |
| `AspNetUserClaims` | Per-user claims | 0 | 0 | 0 | Skipped: the app uses role claims |
| `AspNetUserLogins` | External sign-in links | 1 | 0 | 1 | Skipped: only a real Google, GitHub or Facebook sign-in should create these |
| `AspNetUserRoles` | User to role | 23 | 8 | 31 | Added by the app: default Member role for each new account |
| `AspNetUsers` | Accounts | 20 | 8 | 28 | Populated |
| `AspNetUserTokens` | Identity tokens | 0 | 0 | 0 | Skipped: security data |
| `AuditLogs` | Admin action history | 33 | 18 | 51 | Written by the app for real admin actions |
| `Comments` | Post comments | 145 | 50 | 195 | Populated |
| `Favourites` | Saved posts | 33 | 42 | 75 | Populated |
| `Follows` | Followers | 22 | 49 | 71 | Populated |
| `FriendshipRequests` | Requests and their state | 30 | 20 | 50 | Populated: accepted and pending |
| `Friendships` | Accepted friends | 23 | 14 | 37 | Added by the app when a request was accepted |
| `Hashtags` | Tags and usage count | 12 | 14 | 26 | Added by the app from post text |
| `HiddenPosts` | Posts a member hid | 11 | 10 | 21 | Added by the app: reporting hides the post for the reporter |
| `Likes` | Post likes | 394 | 220 | 614 | Populated |
| `Notifications` | Member notifications | 739 | 518 | 1257 | Added by the app as a side effect |
| `PostHashtags` | Post to hashtag | 14 | 39 | 53 | Added by the app from post text |
| `Posts` | Posts | 175 | 28 | 203 | Populated: 17 with a photo |
| `Reports` | Reports on posts | 9 | 10 | 19 | Populated: open, dismissed and deleted cases |
| `SiteSettings` | Site options | 1 | 1 | 2 | Maintenance message only; maintenance mode is off |
| `Stories` | 24-hour stories | 25 | 24 | 49 | Populated: one per demo account |

## Relationships

- Posts, stories, comments, likes, favourites, follows and requests belong to accounts, so accounts were created first.
- Comments, likes, favourites, reports and hashtag links also need a post.
- `Likes`, `Favourites`, `Reports` and `PostHashtags` use composite keys, so a duplicate cannot be stored.
- `HiddenPosts`, `Notifications`, `AuditLogs` and `SiteSettings` have no foreign keys, so they were checked with queries.

![Newest posts with engagement](screenshots/database/posts-with-engagement.png)

![Reports and their state](screenshots/database/reports.png)

![Notifications by type](screenshots/database/notifications-by-type.png)

## How the data was added

- Scripts signed in as each demo account and used the application's own endpoints. Validation, notifications, hashtags, friendships and audit entries therefore came from the real code.
- **Direct SQL was used only for dates.** Posts created in one minute would all say "just now". An `UPDATE` spread the dates of rows created by this work over the previous days. Checksums confirmed that the dates of older posts, and of likes on them, did not change. Audit log dates were not altered.
- Some notifications created by this run were marked read, so badges look realistic.
- Photos are stock images without identifiable people. New accounts have generated initials as avatars.
- The application ran with outgoing mail turned off, so no message was sent. New accounts were confirmed by an administrator through the panel.

The scripts are in `docs/testing/scripts/`, which is **git-ignored and local to the development machine**.

## Duplicate prevention

Like, favourite and follow endpoints are toggles: sending one twice would undo it. The seeder checks the database before every action. A second full run added 0 rows.

## Backup

A copy-only backup with checksum was taken before the first write, and passed `RESTORE VERIFYONLY`. It is in the SQL Server instance's default backup folder as `Wegoo_pre-demo-population_2026-12-23.bak`.

## Side effects on existing data

- The Favourites test removed and re-saved favourites belonging to `user8` and `user15`. The posts are the same, but the saved dates are new and the authors received extra notifications.
- Usage counts rose on existing hashtags that new posts used.
- One announcement went to all other 27 accounts, including the two that are not demo accounts.
- `tarek.mahmoud`, a new account, was banned and unbanned three times while testing. It is active.

## Integrity checks

All returned 0: notifications pointing at missing users or posts, duplicate or self follows, duplicate friendships, replies dated before their post, posts dated before their author joined, dates in the future, and missing image files.

## Limitations

- **Stories expire after 24 hours.** The newest batch runs out at about 04:44 Egypt time on 24 December 2026.
- One `HiddenPosts` row from 11 December points to a post that no longer exists. It is harmless and was not touched.
- Two accounts have follow rows dated before their join date.
- The dashboard activity chart has a tall peak on 22 December, when the earlier demo data was created. It was not reshaped.
