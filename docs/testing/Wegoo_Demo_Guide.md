# Wegoo — Demo Recording Guide

**App:** http://localhost:5555 · start with `dotnet run --launch-profile http` from `Circle.Web`
**Passwords:** use the values in `C:\Users\moham\.wegoo-demo.env` (`WEGOO_ADMIN_PASSWORD` for admin, `WEGOO_USER_PASSWORD` for user1–15). Type them carefully — 3 wrong attempts lock the account for 5 minutes.

> ⏰ **Record before ~20:38 Egypt time on 23 Dec 2026.** Seeded stories expire 24 h after creation. If you record later, the strip will be empty until someone clicks *Add Story* (still a fine demo, see Part 4).

Before recording: use a normal (not incognito-restricted) browser window at ~1400 px width, zoom 100 %, close DevTools. Sign out between accounts (avatar menu top-right → **Log out**, or open `/Auth/Logout`).

| Account | Role in the demo |
|---|---|
| admin@wegoo.com | original administrator |
| user1@wegoo.com, user2@wegoo.com | promoted administrators |
| user3@wegoo.com | **Moderator** (reports + posts + comments + stories only) |
| user5@wegoo.com | main "regular user" (frontend dev persona) |
| user4, user10, user15 | extra members |

---

## Part 1 — Regular user experience (user5) · ~4 min

1. **Login** — open `/Auth/Login`, sign in as `user5@wegoo.com`.
   *Expect:* Home feed; header shows *user 5*; bell with unread notifications.
2. **Stories** — top of the feed.
   *Expect:* `Add Story`, then **user 5** (badge "2"), then wegoo admin, user 1, user 2 … Click user 5's card → carousel of 2 stories. Use the `»` arrow to scroll the strip.
3. **Feed** — scroll slowly. Point out the mix of Arabic/English posts, images (villa photos, code screenshot, Arabic quote cards), likes and comment counts. Good posts to stop on:
   * user15 "I GOT THE JOB!!! 🎉" — several congratulation comments.
   * user4 "البسبوسة ولا الكنافة؟" — a comment "war" in Arabic.
   * user1 debounce-vs-throttle screenshot post.
4. **Create a post** — click *What do you have in mind?*, type e.g. `Recording a demo of Wegoo today 🎬 #Wegoo`, attach any small `.jpg` (≤ 3 MB), *Post*.
   *Expect:* the post appears at the top instantly (AJAX) with the image.
5. **Like / comment** — like user9's "Hot take: SQL is the most underrated…" post; add a comment `JOINs forever 💯`.
   *Expect:* heart turns red, counter +1; comment appears under the post.
6. **Favourite** — click the bookmark icon on any post → open **Favourites** in the left menu.
   *Expect:* the post is listed there.
7. **Friend requests** — left menu **Friends**.
   *Expect:* a pending request **from user 3** → click *Accept*. user5's friends: user 1, user 14, user 12 (+ user 3 now).
   Send a new request from *People You May Know* (right column) → *Add Friend*.
8. **Notifications** — click the bell.
   *Expect:* likes, comments, favourites and friend-request notifications from other users; clicking one opens the post in a modal.
9. **Private post** — on your own post use the ⋯ menu → **Set As Private** (🔒); the same item then reads **Set As Public**. user5 already has one private post: "Weekend plan: no laptop…".

## Part 2 — Moderation experience · ~4 min

1. **Report a post (as a member)** — still as user5 (or log in as user4): find user14's post "🔞 Click my profile for EXCLUSIVE content…" → ⋯ → *Report* → in **Tell us what's wrong** type `Inappropriate content` → submit.
   *Expect:* toast "Post reported successfully 🚫" and the post disappears **for you only**.
   (If you already reported it: "You already reported this post".)
2. **Log out → log in as `admin@wegoo.com`.** *Expect:* redirected to the **Admin dashboard** (`/Admin`).
3. **Open Reports** (sidebar, red badge **4**).
   *Expect:* queue with post #128 (user 12, 3 reports — Spam), #204 (user 8 — Harassment), #162 (user 14 — Inappropriate), #66 (older post).
4. **Review reasons** — click *Review* on #128.
   *Expect:* post content ("🎁🎁 FREE GIFT CARDS!!!…"), the list of reporters (user 3, user 7, user 9) and their reason *Spam*.
5. **Delete the spam post** — **Delete post** (confirm the dialog). *Expect:* "Post deleted.", it leaves the queue.
6. **Dismiss a report** — Review #162 → **Dismiss**. *Expect:* "N report(s) dismissed and the post is visible again."
7. **Hidden / deleted posts** — sidebar **Posts** → status filter **Deleted**.
   *Expect:* #128 (just deleted), #144 "Speedrun attempt #47…" and #199 "Shooting in RAW…". Open #144 → **Restore post** → it is back in the feed.
8. **Private posts** — Posts → status filter **Private**.
   *Expect:* #186 (user6 "Wear your seatbelt…"), #206 (user10 "Burnout is real…"), #193 (user13), #217 (user5). Open one → **Make public** / **Make private** toggles it.
9. Optional: **Comments** and **Stories** pages show all comments and the active stories with delete buttons.

> Explain on camera: *Deleted* = moderation decision, hidden from everyone (incl. the author) and restorable; *Private* = only the owner sees it. Reports have no status workflow — a report is either open or closed (dismissed / post deleted).

## Part 3 — Administration · ~4 min

1. **Dashboard** — tiles (users, posts, comments, active stories, reported posts), *Activity – last 30 days* chart (spike today = seeded activity), *Top hashtags*, *New members*, *Recent admin activity*.
2. **Users** — list with search; open *user 1*.
   *Expect:* roles **Admin + Member** (promoted). Show the Ban panel (don't ban during the demo unless you want to).
3. **Roles & permissions** — roles: Admin, Member, **Moderator**. Click *Permissions* on Moderator.
   *Expect:* ticked: dashboard.view, reports.view, reports.resolve, posts.view, posts.moderate, comments.view, comments.delete, stories.view. Note that Admin is locked ("always has every permission") and Member cannot receive permissions.
4. **Permission restrictions** — log out, log in as **user3@wegoo.com** (Moderator).
   *Expect:* lands on the normal feed; open `http://localhost:5555/Admin` manually. Sidebar shows only Dashboard, Posts, Reports, Comments, Stories.
   Type `/Admin/Users` in the address bar → **Access Denied** page. Same for `/Admin/Roles`.
5. Log in as a plain member (**user4**) → `/Admin` → **Access denied**.
6. **Audit log** (as admin) — entries for role changes, role creation, permissions, dismiss, delete, restore, made private — each with who/when.
7. **Settings** — page size, maintenance mode (show, don't enable).

## Part 4 — Stories fix demonstration · ~2 min

Goal: whoever logs in sees **their own story right after Add Story**.

| Step | Account | Page | Expected strip (first cards) |
|---|---|---|---|
| 1 | user5 | `/` | Add Story · **user 5** · wegoo admin · user 1 … |
| 2 | user10 | `/` | Add Story · **user 10** · wegoo admin · user 1 … |
| 3 | user15 | `/` | Add Story · **user 15** · wegoo admin · user 1 … |
| 4 | admin | `/` (click *Back to Wegoo* from the admin panel) | Add Story · **wegoo admin** · user 1 · user 2 … |
| 5 | user10 | press F5 | unchanged — user 10 still first |
| 6 | user12 | click **Add Story** → choose an image → *Share* | toast "Story created successfully"; user 12's card moves right after Add Story; no duplicate card |
| 7 | user12 | open *Friends*, then *Feed* again | user 12 still first |

Talking point: before the fix the cards were in story-creation order, so user5 appeared 6th, user10 11th and user15 last (see `Stories_Ordering_Fix_Report.md`).

## Troubleshooting

* **Stories strip empty** — stories older than 24 h are hidden; add new ones with *Add Story*.
* **Image upload does nothing** — only `.jpg .jpeg .png .avif .heic` (lower-case) up to 3 MB are accepted.
* **Account locked** — wait 5 minutes (3 wrong passwords).
* **Moderator lands on the feed** — expected; go to `/Admin`.
* Console shows errors from `post.js` / `PostActions.js` — pre-existing, harmless for the demo.

## Reset / reverse after the demo

* Roles: Admin > Users > user 1 / user 2 → untick *Admin*; user 3 → untick *Moderator*; Roles → delete *Moderator* (if desired).
* Deleted posts can be restored from Admin > Posts › Deleted; private posts toggled back from post details.
* Full record of created ids: `docs/testing/demo-data-manifest.json`.
