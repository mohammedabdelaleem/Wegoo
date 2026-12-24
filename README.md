# Wegoo

**A social media web application built with ASP.NET Core 9 MVC, Entity Framework Core, SQL Server, ASP.NET Core Identity and SignalR.**

Members share posts and 24-hour image stories, react with likes, comments and favourites, build a network of friends and followers, and get live notifications. Staff use a permission-based admin panel to review reports, moderate content and manage users, roles and settings. Every admin action is written to an audit log.

![.NET 9](https://img.shields.io/badge/.NET-9.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%2B%20Razor-512BD4)
![EF Core 9](https://img.shields.io/badge/EF%20Core-9-6DB33F)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![SignalR](https://img.shields.io/badge/Real--time-SignalR-0A7BBB)
![Identity](https://img.shields.io/badge/Auth-ASP.NET%20Core%20Identity-5C2D91)
![Bootstrap 5.3](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)
![jQuery 3.7](https://img.shields.io/badge/jQuery-3.7-0769AD?logo=jquery&logoColor=white)

**Highlights**

- Server-rendered Razor UI with jQuery AJAX and partial views for posts, comments, stories and friend actions.
- Persisted notifications pushed in real time to the recipient through SignalR.
- Fine-grained admin permissions stored as role claims, with custom roles such as *Moderator*.
- Report queue with dismiss, delete and restore actions, a 5-report auto-hide threshold and an audit trail.
- Soft-deleted and private posts, per-user hidden posts, and hashtags with usage counts.

---

## Table of contents

1. [Project overview](#project-overview)
2. [Screenshots](#screenshots)
3. [Features](#features)
4. [Technology stack](#technology-stack)
5. [System architecture](#system-architecture)
6. [Database design](#database-design)
7. [Authentication and authorization](#authentication-and-authorization)
8. [Moderation workflow](#moderation-workflow)
9. [Real-time notifications](#real-time-notifications)
10. [Main user workflows](#main-user-workflows)
11. [Engineering concepts](#engineering-concepts)
12. [Project structure](#project-structure)
13. [Getting started](#getting-started)
14. [Testing and demo results](#testing-and-demo-results)
15. [Security considerations and known issues](#security-considerations-and-known-issues)
16. [Future improvements](#future-improvements)
17. [Further documentation](#further-documentation)
18. [Author](#author)

---

## Project overview

Wegoo is a single ASP.NET Core MVC web application. HTML is rendered on the server with Razor, and the interactive parts of each page talk to MVC actions over AJAX. It is **not** a single-page application, and there is no separate frontend project.

It has three kinds of user:

| User type | What they can do |
|---|---|
| **Member** (default role) | Register or sign in (also with Google, GitHub or Facebook), keep a profile, publish posts and stories, like, comment, bookmark, report or hide posts, send and answer friend requests, follow people, receive notifications |
| **Administrator** (`Admin` role) | Everything a member can do, plus every admin permission. Admins can create roles and decide what each role may do |
| **Staff with a custom role** (for example *Moderator*) | Only the admin pages and actions their role's permissions allow. The sidebar shows only those modules |

**Member experience.** The home feed shows a stories strip, with *Add Story* first and the member's own story right after it. Below that are a post composer, the posts the member may see (newest first), "People you may know" suggestions with mutual-friend counts, and trending hashtags. Members also get a favourites page, a friends page (friends, suggestions, received and sent requests), profile pages with followers and following, and account settings.

**Administrative experience.** `/Admin` is a separate, permission-aware panel. It has a dashboard with statistics and a 30-day activity chart, plus user management (ban, unban, roles, delete), roles and permissions, posts, the report queue, comments, stories, hashtags, announcements, the audit log and site settings (maintenance mode, page size).

---

## Screenshots

These screenshots come from the local demo environment that was seeded and tested for this project (see [Testing and demo results](#testing-and-demo-results)). Large profile photos and non-demo e-mail addresses are blurred.

### Member home feed and stories

![Home feed with stories strip, post composer, suggestions and trending hashtags](docs/screenshots/home-feed.png)
*Home feed for a member: stories strip, post composer, mixed Arabic and English posts, "People you may know" and trending hashtags.*

![The signed-in member's own story appears right after the Add Story card](docs/screenshots/stories-own-story-first.png)
*Story ordering: the signed-in member (here the last seeded account) sees their own story right after* Add Story.

![Story uploaded through the Add Story dialog](docs/screenshots/story-created.png)
*A story created through the* Add Story *dialog. It appears in place, without a page reload.*

<details>
<summary>Mobile layout</summary>

<img src="docs/screenshots/home-feed-mobile.png" alt="Home feed on a 390 px wide screen" width="320">

*The same feed at 390 × 844 with the bottom navigation bar.*
</details>

### Posts, favourites and profiles

![Favourites page](docs/screenshots/favorites/favorites-desktop.png)
*Favourites, redesigned: author, preview, photo, activity and saved date, with* View post *and one-click removal. Details are in [the redesign notes](docs/Favorites-UI-Redesign.md).*

<details>
<summary>Favourites on mobile, and the empty state</summary>

<img src="docs/screenshots/favorites/favorites-mobile.png" alt="Favourites on a 390 px wide screen" width="320">

![Favourites empty state](docs/screenshots/favorites/favorites-empty-state.png)
</details>

![Post with comments](docs/screenshots/public/post-with-comments.png)
*A post with likes and comments.*

![User profile with posts, friends and followers](docs/screenshots/user-profile.png)
*A profile page: post, follower and following counts, the user's posts, friends and followers.*

### Friends and social features

![Friends page](docs/screenshots/friends.png)
*Friends page with tabs for all friends, suggestions, received and sent requests.*

![Notification menu](docs/screenshots/public/notifications.png)
*The notification menu, unread first.*

### Admin dashboard

![Admin dashboard](docs/screenshots/admin/dashboard.png)
*Dashboard: user, post, comment, active-story and reported-post counters, a 30-day activity chart, top hashtags, new members and recent admin activity.*

### Reports and moderation

![Reported posts queue](docs/screenshots/admin/reports-queue.png)
*The report queue, most-reported first.*

![Reviewing a reported post](docs/screenshots/admin/report-review.png)
*Reviewing one post: reasons, reporters, and the two decisions (dismiss the reports or delete the post).*

<details>
<summary>Deleted and private posts, stories, audit log</summary>

![Admin posts filtered to deleted](docs/screenshots/admin-posts-deleted.png)
*Soft-deleted posts. Each can be opened and restored.*

![Admin posts filtered to private](docs/screenshots/admin-posts-private.png)
*Private posts, whether made private by their owner or by an admin.*

![Admin stories](docs/screenshots/admin-stories.png)
*Active stories, with an option to include expired ones.*

![Audit log](docs/screenshots/admin/audit-log.png)
*Audit log: bans, settings, announcements, report decisions and account confirmations.*
</details>

### Roles and permissions

![Roles and permissions](docs/screenshots/admin-roles.png)
*Built-in Admin and Member roles, and a custom Moderator role with 8 permissions.*

![Moderator permissions](docs/screenshots/admin-moderator-permissions.png)
*Permission editor for the Moderator role. Each module lists its permissions, and the first one controls the sidebar entry.*

![Users with their roles](docs/screenshots/admin-users-roles.png)
*Users and their roles (Admin, Member, Moderator).*

![Moderator view of the admin panel](docs/screenshots/moderator/dashboard.png)
*The same panel seen by a Moderator: only Dashboard, Posts, Reports, Comments and Stories are available.*

> No screenshots exist yet of the sign-in pages or the open notification menu, so those areas are described in text only.

---

## Features

### Authentication and account management

- Registration with an optional profile picture. **A confirmed e-mail is required to sign in.** The confirmation link is sent by SMTP.
- Sign-in and sign-out. Accounts lock for **5 minutes after 3 failed attempts**.
- Password reset by e-mail (`VerifyEmail`, then `SentEmail`, then `ChangePassword`).
- External sign-in with **Google, GitHub and Facebook** (needs client ids in configuration).
- Account page to change the profile picture, the name and bio, and the password.
- Unique e-mail addresses and a minimum password length of 8.

### Posts

- Create posts with text, an image, or both (AJAX). Edit your own posts.
- **Image upload**: `.jpg`, `.jpeg`, `.png`, `.avif`, `.heic`, up to 3 MB, stored under `wwwroot/Uploads/Posts` with time-ordered GUID file names.
- **Ownership**: only the author can edit a post or delete it from the member UI. Other members can **hide** a post for themselves.
- **Soft delete**: deleted posts stay in the database (`IsDeleted`) and an admin can restore them.
- **Public or private**: a private post is visible to its owner, and also to Admin-role members in the feed.
- **Hashtags**: `#tags` are extracted from the text, stored in lower case with a usage count, and shown under "Trends for you" and in the admin panel.
- **Likes and favourites**: toggles, one per user per post, enforced by composite primary keys.
- **Favourites page**: saved posts with author, preview, photo, like and comment counts and saved date. Open a post in a dialog, or remove it in place.
- **Comments**: add, list and remove comments.
- **Reports**: one open report per user per post, with a free-text reason. Reporting also hides the post for the reporter.

### Stories

- Image stories, uploaded through a dialog with AJAX. The new card is inserted without a reload.
- A story is **active for 24 hours** after creation. Older stories are filtered out by query, and no background job deletes them.
- Stories are grouped per user, and a carousel opens a user's active stories.
- **The signed-in user's story is always shown right after the *Add Story* card**, both on page load and after creating a story. Other users keep their existing order. This fix was verified for all 16 demo accounts.
- Friends get a notification when a story is posted.
- Stories have **no caption or text field** in the current implementation.

### Social features

- **Friend requests**: send, accept or reject; remove a friend. Duplicate and reverse-duplicate requests are refused.
- **Accepting** a request creates the friendship and makes the sender follow the receiver, in one database transaction.
- **Follow and unfollow**, with follower and following lists on profiles.
- **Friend suggestions** with mutual-friend counts.

### Notifications

- Stored in the `Notifications` table and pushed live over SignalR (client event `newNotification`).
- Events: new post and new story (to all friends); like, favourite and comment (to the post author, never to yourself); friend request and accepted request; admin announcements.
- Unread badge, a notification menu (unread first), mark-as-read, and click-through to the post, story or Friends page.

Details are in [Real-time notifications](#real-time-notifications).

### Administration

| Module | What it does | Permissions |
|---|---|---|
| Dashboard | Counters, 30-day growth chart, top hashtags, new members, recent admin activity | `dashboard.view` |
| Users | Search and filter, details, ban or unban, confirm e-mail, change roles, delete permanently | `users.view`, `users.ban`, `users.roles`, `users.delete` |
| Roles & permissions | Create and delete roles, tick permissions per role | `roles.view`, `roles.manage` |
| Posts | Filter (including deleted and private), details, delete, restore, make private or public | `posts.view`, `posts.moderate` |
| Reports | Reported posts, most reported first; review; dismiss reports; delete post | `reports.view`, `reports.resolve` |
| Comments | List and delete | `comments.view`, `comments.delete` |
| Stories | Active stories, optionally expired ones; delete | `stories.view`, `stories.delete` |
| Hashtags | List and remove | `hashtags.view`, `hashtags.delete` |
| Announcements | Notify everyone or the members of one role | `announcements.send` |
| Audit log | Filter by module, admin and date | `audit.view` |
| Settings | Maintenance mode and message, admin page size | `settings.view`, `settings.manage` |

Built-in safety rules:

- Only an Admin can grant or remove the Admin role.
- The last administrator cannot lose the role, and administrators cannot be deleted.
- The built-in roles cannot be deleted, and the Admin role's permissions cannot be edited.
- Every admin POST is antiforgery-protected.

---

## Technology stack

| Area | Technology | Used for |
|---|---|---|
| Runtime | .NET 9, C# | All five projects target `net9.0` |
| Web framework | ASP.NET Core MVC, Razor views, partial views, view components, areas | Server-rendered UI, the `/Admin` area |
| Data access | Entity Framework Core 9 (SQL Server provider), code-first migrations, Fluent API | `AppDbContext`, entity configurations, seed data |
| Database | Microsoft SQL Server | Relational storage (the demo ran on SQL Server 2025 Developer Edition) |
| Identity | ASP.NET Core Identity (`ApplicationUser`, `ApplicationRole`), cookie authentication | Accounts, roles, lockout, e-mail and password tokens |
| External login | `Microsoft.AspNetCore.Authentication.Google`, `…Facebook`, `AspNet.Security.OAuth.GitHub` | Social sign-in |
| Authorization | Custom `IAuthorizationPolicyProvider` and handlers, role claims | Permission-based admin access |
| Real time | ASP.NET Core SignalR, SignalR JavaScript client | Live notifications |
| Mapping | Mapster | View model and DTO mapping |
| E-mail | `System.Net.Mail.SmtpClient` | Confirmation and password-reset mail |
| Frontend | jQuery 3.7.1, Bootstrap 5.3, Bootstrap Icons, Font Awesome, SweetAlert2, Toastr | AJAX interactions, layout, dialogs, toasts |
| Charts | Chart.js 2.9.4 | Admin dashboard activity chart |

`Stripe.net` and `SharpGrip.FluentValidation.AutoValidation.Mvc` are referenced by `Wegoo.Utilities`, but no payment or FluentValidation feature is implemented. They are listed here for completeness, not as features.

---

## System architecture

Wegoo is a **layered monolith**: one ASP.NET Core application, split into five projects.

```mermaid
flowchart TB
    subgraph Browser
        V["Razor-rendered pages<br/>Bootstrap 5"]
        J["jQuery AJAX modules"]
        S["SignalR JS client"]
    end

    subgraph Web["Wegoo.Web (Circle.Web)"]
        C["MVC controllers<br/>Home, Post, Story, Comment, Report,<br/>Friends, Follow, Notification, Account, Auth"]
        A["Admin area<br/>AdminControllerBase + HasPermission"]
        R["Razor views, partials,<br/>view components"]
    end

    subgraph Infra["Wegoo.Infrastructure"]
        SV["Services<br/>Post, Friendship, Follow, Notification,<br/>File, Email, Admin*, Audit, Settings"]
        U["UnitOfWork and repositories"]
        DB["AppDbContext (EF Core 9)"]
        H["NotificationsHub"]
        I["ASP.NET Core Identity"]
    end

    SQL[("SQL Server")]
    FILES[("wwwroot/Uploads")]

    V -->|"GET / form POST"| C
    J -->|"AJAX: JSON or partial HTML"| C
    J --> A
    V --> A
    C --> R
    A --> R
    C --> SV
    C --> U
    A --> SV
    C --> I
    SV --> U
    SV --> DB
    U --> DB
    I --> DB
    DB --> SQL
    SV --> FILES
    SV -->|"IHubContext: Clients.User"| H
    H <-->|"newNotification"| S
```

| Layer | Responsibility |
|---|---|
| **Razor views and jQuery** | Render HTML on the server. jQuery posts actions and swaps returned partials (for example `_SinglePost`, `_SingleStory`, `_CommentsPostContainer`) into the page |
| **Controllers** | Thin MVC actions. Most are `[Authorize]`. They read the current user from cookie claims and call services or the Unit of Work |
| **Admin area** | Controllers derive from `AdminControllerBase` (admin-access policy and automatic antiforgery validation). Each action declares `[HasPermission("module.action")]`. Modules (`IAdminModule`) are discovered by reflection and build the sidebar and the permission editor |
| **Services** | Business rules: hashtag sync, friendship transactions, notification fan-out, file validation, admin moderation with audit logging |
| **UnitOfWork and repositories** | Generic repository per aggregate. `CompleteAsync()` saves once |
| **EF Core and SQL Server** | `AppDbContext : IdentityDbContext<ApplicationUser>`, with Fluent API configurations |
| **SignalR** | An empty hub at `/notificationHub`. Services push to users through `IHubContext` |

See [`docs/architecture/SYSTEM_ARCHITECTURE.md`](docs/architecture/SYSTEM_ARCHITECTURE.md) for the request lifecycle, the middleware pipeline and the client-side modules.

---

## Database design

The model has 15 domain entities, plus the extended Identity user (`ApplicationUser`) and role (`ApplicationRole`). Key choices:

- **Composite primary keys** on `Likes`, `Favourites`, `Reports` (`UserId, PostId`) and `PostHashtags` (`HashtagId, PostId`), so duplicates are impossible.
- **Soft delete** (`Post.IsDeleted`) and **visibility** (`Post.IsPrivate`) flags. Closed reports are kept (`Report.IsDeleted`).
- A **denormalised counter** `Post.NrOfReports` drives the auto-hide rule.
- **Restrictive delete behaviour**: every convention cascade is turned into `Restrict`, and only a few relationships cascade explicitly.
- **No foreign keys on purpose** for `Notifications` and `AuditLogs`, so history survives deletes.

```mermaid
erDiagram
    ApplicationUser ||--o{ Post : writes
    ApplicationUser ||--o{ Story : publishes
    ApplicationUser ||--o{ Comment : writes
    ApplicationUser ||--o{ Like : gives
    ApplicationUser ||--o{ Favourite : saves
    ApplicationUser ||--o{ Report : files
    ApplicationUser ||--o{ FriendshipRequest : "sends / receives"
    ApplicationUser ||--o{ Friendship : "sender / receiver"
    ApplicationUser ||--o{ Follow : "follower / following"
    Post ||--o{ Comment : has
    Post ||--o{ Like : has
    Post ||--o{ Favourite : has
    Post ||--o{ Report : receives
    Post ||--o{ PostHashtag : tagged
    Hashtag ||--o{ PostHashtag : used_in

    ApplicationUser {
        string Id PK
        string FullName
        string ImageName
    }
    Post {
        int Id PK
        string UserId FK
        string Content
        string ImgName
        bool IsPrivate
        bool IsDeleted
        int NrOfReports
    }
    Story {
        int Id PK
        string UserId FK
        string ImgName
        datetime CreatedDate
    }
    Comment {
        int Id PK
        string UserId FK
        int PostId FK
    }
    Like {
        string UserId PK, FK
        int PostId PK, FK
    }
    Favourite {
        string UserId PK, FK
        int PostId PK, FK
    }
    Report {
        string UserId PK, FK
        int PostId PK, FK
        string Reason
        bool IsDeleted
    }
    Hashtag {
        int Id PK
        string Title
        int Count
    }
    PostHashtag {
        int HashtagId PK, FK
        int PostId PK, FK
    }
    FriendshipRequest {
        int Id PK
        string SenderId FK
        string ReciverId FK
        string Status
    }
    Friendship {
        int Id PK
        string SenderId FK
        string ReciverId FK
    }
    Follow {
        int Id PK
        string FollowerId FK
        string FollowingId FK
    }
```

`HiddenPosts`, `Notifications`, `AuditLogs` and `SiteSettings`, and the Identity and permission tables, are covered in [`docs/architecture/DATABASE_DESIGN.md`](docs/architecture/DATABASE_DESIGN.md). That document has four detailed ER diagrams, the complete delete-behaviour table, the indexes and a note on migrations.

---

## Authentication and authorization

**Authentication** answers *who is this?* **Authorization** answers *what may they do?*

- **Authentication** uses ASP.NET Core Identity with a cookie named `Cookie` (HttpOnly, 7-day sliding expiration). Sign-in requires a confirmed e-mail, and accounts lock after 3 failed attempts for 5 minutes. A custom `UserClaimsPrincipalFactory` adds the full name and profile image to the cookie, so views and notifications don't need to query the user.
- **Member pages** require any signed-in user (`[Authorize]`). Ownership rules, such as "only the author edits a post", are checked in actions and services.
- **The admin area** uses two layers:
  1. `AdminAccess` policy on every admin controller. It passes for members of the `Admin` role, or for users whose roles grant **at least one** permission.
  2. `[HasPermission("x.y")]` on each action. A custom policy provider creates the policy `perm:x.y` on demand, and `PermissionHandler` checks it. Admins always pass; other users need a role claim `permission = x.y`.
- Permissions are stored in `AspNetRoleClaims` and cached per role for 2 minutes. Saving a role's permissions clears that role's cache entry.

```mermaid
flowchart TD
    A[Request] --> B{Signed in?}
    B -- No --> L["/Auth/Login"]
    B -- Yes --> C{"Path under /Admin?"}
    C -- No --> M["Member controller<br/>[Authorize] + ownership checks"]
    C -- Yes --> D{"AdminAccess:<br/>Admin role, or roles with at least 1 permission?"}
    D -- No --> X["/Auth/AccessDenied"]
    D -- Yes --> E{"HasPermission('x.y'):<br/>Admin role, or role claim permission = x.y?"}
    E -- No --> X
    E -- Yes --> F[Run admin action]
```

| | Admin | Moderator (demo role) | Member |
|---|---|---|---|
| Admin area | Yes | Yes | No (Access Denied) |
| Dashboard, Posts, Reports, Comments, Stories | All actions | View; moderate posts; resolve reports; delete comments | — |
| Users, Roles, Audit, Settings, Announcements, Hashtags | All actions | No | — |

The Moderator role was created through the UI with exactly 8 permissions: `dashboard.view`, `reports.view`, `reports.resolve`, `posts.view`, `posts.moderate`, `comments.view`, `comments.delete` and `stories.view`. It is a demo configuration, not a built-in role.

---

## Moderation workflow

A report is a `Report` row (`UserId`, `PostId`, free-text `Reason`, `IsDeleted`). There is **no Pending, Reviewed or Resolved status field**: a report is either *open* (`IsDeleted = 0`) or *closed* (`IsDeleted = 1`).

```mermaid
flowchart TD
    R["Member reports a post<br/>POST /Report/AddPostReport"] --> S["Report row saved (open)<br/>Post.NrOfReports + 1<br/>post hidden for the reporter"]
    S --> T{"NrOfReports >= 5?"}
    T -- Yes --> H["Hidden from non-admin feeds<br/>(still in the admin queue)"]
    T -- No --> Q
    H --> Q["Admin / Moderator opens Reports<br/>(reports.view)"]
    Q --> V["Review: reasons + reporters"]
    V --> D1{"Decision<br/>(reports.resolve)"}
    D1 -- "Dismiss reports" --> DS["Open reports closed<br/>NrOfReports reset to 0<br/>post visible again"]
    D1 -- "Delete post" --> DL["Post.IsDeleted = 1<br/>open reports closed"]
    DL --> RS{"Later: Restore<br/>(posts.moderate)"}
    RS -- Restore --> RV["Post.IsDeleted = 0<br/>(report counter unchanged)"]
    DS --> AU[("AuditLogs row")]
    DL --> AU
    RV --> AU
```

- A member cannot file a second *open* report on the same post. Reporting hides the post for the reporter only.
- The 5-report threshold comes from `SharedData.MaxNumberOfReports`. A demo post with 5 reports is hidden from the feed and stays in the review queue.
- Admins can also make a post private or public from Admin > Posts. That action is audited too.

---

## Real-time notifications

Notifications are **persisted first, then pushed**. A user who is offline sees them on the next page load, and a connected user sees them immediately.

```mermaid
sequenceDiagram
    autonumber
    participant A as Actor (browser)
    participant C as MVC controller
    participant N as NotificationService
    participant DB as SQL Server
    participant H as IHubContext (NotificationsHub)
    participant R as Recipient (browser)

    R->>H: connection.start() to /notificationHub
    A->>C: AJAX action (like, comment, friend request, ...)
    C->>N: SendNotificationAsync(dto)
    N->>DB: INSERT Notification, COUNT unread
    N->>H: Clients.User(recipientId).SendAsync("newNotification", dto)
    H-->>R: newNotification
    R->>R: prepend item, update unread badge
    R->>C: POST /Notification/MarkAsRead (on click)
```

- **Hub**: `NotificationsHub` at `/notificationHub`. It has no client-callable methods, and the server pushes through `IHubContext`.
- **Targeting**: `Clients.User(userId)`, using the Identity user id from the cookie. Every open tab of the recipient receives the event.
- **Fan-out**: new posts and stories create one notification per friend in a single `SaveChanges`, then push to all friends concurrently.
- **Reconnection**: not enabled. `withAutomaticReconnect()` is commented out, so after a dropped connection live updates resume on the next page load.
- **Delivery** is best-effort. The database is the source of truth.

Full details, every event type and its trigger, and more sequence diagrams are in [`docs/architecture/NOTIFICATION_FLOW.md`](docs/architecture/NOTIFICATION_FLOW.md).

---

## Main user workflows

<details>
<summary><b>Create a post</b></summary>

```mermaid
sequenceDiagram
    participant B as Browser (PostActions.js)
    participant C as PostController.CreatePost
    participant S as PostService
    participant F as FileService
    participant DB as SQL Server
    participant N as NotificationService
    B->>C: multipart POST Content + Image
    C->>S: CreatePostAsync
    S->>F: UploadImageAsync (extension, 3 MB limit)
    F-->>S: stored file name, or "" if rejected
    S->>S: extract #hashtags, update counts
    S->>DB: INSERT Post, Hashtags, PostHashtags (one SaveChanges)
    C->>N: SendNotificationIntoFriendsAsync("NewPost")
    C-->>B: JSON (post id, content, image, author) used to render the new card
```
</details>

<details>
<summary><b>Interact with a post (like, favourite, comment)</b></summary>

```mermaid
flowchart LR
    A["Click like or bookmark"] --> B["AJAX POST<br/>TogglePostLike / TogglePostFavourite"]
    B --> C{"Row exists?<br/>(PK UserId + PostId)"}
    C -- yes --> D[Remove row]
    C -- no --> E[Insert row]
    K["Submit a comment"] --> L["AJAX POST AddComment"]
    L --> M[Insert Comment row]
    M --> F
    E --> F{"Actor is post author?"}
    F -- No --> G["Persist and push notification"]
    F -- Yes --> H[No notification]
    D --> I[Return updated partial / JSON]
    G --> I
    H --> I
```
</details>

<details>
<summary><b>Friend request lifecycle</b></summary>

```mermaid
stateDiagram-v2
    [*] --> Pending: SendFriendRequest (no duplicate, no existing friendship)
    Pending --> Accepted: receiver accepts
    Pending --> Rejected: receiver rejects
    Accepted --> Friends: same transaction creates Friendship + Follow (sender follows receiver)
    Friends --> [*]: RemoveFriend
    Rejected --> [*]
```

Notifications go out when a request is sent and when it is accepted. A rejection sends none.
</details>

<details>
<summary><b>Story creation and viewing</b></summary>

```mermaid
sequenceDiagram
    participant B as Browser (story.js)
    participant C as StoryController
    participant DB as SQL Server
    participant N as NotificationService
    B->>C: POST /Story/CreateStory (FormData image)
    C->>DB: INSERT Story (CreatedDate = UtcNow)
    C->>N: notify friends ("Story")
    C-->>B: _SingleStory partial (latest story)
    B->>B: remove old own card, insert new card right after Add Story
    B->>C: GET /Story/GetUserStories?userId=... (card clicked)
    C-->>B: _StoryCarousel (stories from the last 24 h)
```
</details>

The report and moderation workflow is shown [above](#moderation-workflow), and notification delivery [here](#real-time-notifications).

---

## Engineering concepts

| Concept | Problem | Implementation | Why it is useful |
|---|---|---|---|
| **ASP.NET Core Identity** | Secure accounts without custom crypto | `AddIdentity<ApplicationUser, ApplicationRole>` with EF stores, token providers, lockout, confirmed e-mail, external OAuth providers | Proven password hashing, tokens and lockout. Extra profile fields live on `ApplicationUser` |
| **Role-based plus permission-based authorization** | "Admin or not" is too coarse for staff | Permissions as role claims; `AdminPolicyProvider` builds `perm:*` policies on demand; `PermissionHandler` and `AdminAccessHandler`; `[HasPermission]` per action | New roles such as Moderator are configured at runtime in the UI, without code changes |
| **Self-registering admin modules** | Adding an admin feature touched several places | `IAdminModule` classes discovered by reflection supply the sidebar entry, permissions, settings and widgets | One class plus one controller adds a module |
| **EF Core relationships and keys** | Integrity and duplicate prevention | Fluent API configurations, composite PKs on join tables, explicit delete behaviour (convention cascades become `Restrict`) | The database rejects duplicate likes and favourites, and accidental cascades are avoided |
| **Transactions** | Multi-step changes must not half-apply | `BeginTransactionAsync` when accepting a friend request (status + friendship + follow) and when permanently deleting a user (all clean-up deletes, inside an execution strategy) | All-or-nothing where it matters most. Other writes rely on a single `SaveChanges` |
| **Soft delete and visibility** | Moderation must be reversible; owners want privacy | `IsDeleted`, `IsPrivate` and per-user `HiddenPosts`, filtered in the feed query | Restore is possible, the history is kept, and each member gets their own view |
| **Hashtag processing** | Discoverable topics and trends | Regex `#\w+`, lower-cased and de-duplicated; `Hashtag.Count` kept in sync on create, edit and delete | Cheap "Trends for you" and top-hashtag widgets |
| **SignalR notifications** | Users should see activity immediately | Persist, then `IHubContext.Clients.User(id)`; batched fan-out to friends | Durable plus real time, with no polling |
| **AJAX and partial views** | Full reloads for every like or comment | jQuery posts return Razor partials or JSON that replace DOM fragments | Fast interactions while the markup stays in Razor |
| **File upload validation** | Untrusted uploads | Extension allow-list, 3 MB limit, GUIDv7 file names, per-feature folders | No user-controlled file names; predictable storage |
| **Audit logging** | Accountability for staff actions | `AuditService.LogAsync(module, action, entityType, entityId, details)` stores the actor, time and IP in a table without foreign keys | Searchable history that survives deletes |
| **Story ordering** | The user's own story appeared wherever creation order put it | `_Stories.cshtml` uses a stable `OrderBy` to put the current user first; `story.js` removes the old own card and inserts the new one after *Add Story* | Predictable UX, with no hard-coded user ids |

---

## Project structure

```text
Wegoo/
├── Wegoo.sln
├── Circle.Web/                     # Web project (assembly: Wegoo.Web) - the only executable
│   ├── Program.cs                  # Middleware pipeline, routes, SignalR hub
│   ├── DependencyInjection.cs      # Identity, cookie, EF Core, OAuth, Mapster, services
│   ├── Controllers/                # Member controllers (Home, Post, Story, Comment, Report, Friends, ...)
│   ├── ViewComponents/             # Trends (hashtags), suggested friends
│   ├── ViewModels/  Mapping/       # Form/page models, Mapster config
│   ├── Views/                      # Razor views and partials
│   ├── Areas/Admin/
│   │   ├── Controllers/            # Dashboard, Users, Roles, Posts, Reports, Comments, Stories, ...
│   │   ├── Infrastructure/         # AdminControllerBase, permission policies, module registry, maintenance middleware
│   │   ├── Modules/                # IAdminModule implementations (sidebar + permissions)
│   │   ├── ViewComponents/         # Dashboard widgets
│   │   └── Views/
│   └── wwwroot/
│       ├── js/                     # jQuery modules, SignalR client
│       ├── css/  lib/              # Styles; Bootstrap, jQuery, Chart.js
│       └── Uploads/                # Posts/, Stories/, Users/ (uploaded images)
├── Wegoo.Application/Interfaces/   # Repository and Unit of Work contracts
├── Wegoo.Domain/                   # Entities and DTOs
├── Wegoo.Infrastructure/
│   ├── Persistance/                # AppDbContext + EntitiesConfigurations
│   ├── Migrations/                 # EF Core migrations
│   ├── Repository/                 # Generic repository, UnitOfWork
│   ├── Services/                   # Domain and admin services
│   └── Hubs/NotificationsHub.cs
├── Wegoo.Utilities/                # Constants (roles, notification types, regex), extensions
├── ADMIN_PANEL.md                  # How to extend the admin panel
└── docs/                           # Favourites, database, testing and video demo guides
    ├── architecture/               # Architecture, database and notification docs
    ├── screenshots/                # Images used in this README
    └── testing/                    # Demo environment reports, manifest, seeding scripts
```

---

## Getting started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- SQL Server (LocalDB, Express or Developer edition)
- EF Core CLI **9.x**, to match the project (`dotnet tool install --global dotnet-ef --version 9.*`). A newer global `dotnet-ef` may fail to load the .NET 9 assemblies.
- Optional: an SMTP account (needed to confirm new accounts) and OAuth apps for Google, GitHub and Facebook.

### 1. Clone

```bash
git clone https://github.com/mohammedabdelaleem/Wegoo.git
cd Wegoo
```

### 2. Configure secrets

`appsettings.json` contains a default local connection string named `constr` and empty placeholders for e-mail and OAuth. Keep real values out of source control with user secrets (the web project already has a `UserSecretsId`):

```bash
dotnet user-secrets set "ConnectionStrings:constr" "Server=<server>;Database=Wegoo;Trusted_Connection=True;TrustServerCertificate=True;" --project Circle.Web

dotnet user-secrets set "EmailSettings:From"       "<sender-address>"   --project Circle.Web
dotnet user-secrets set "EmailSettings:SmtpServer" "<smtp-host>"        --project Circle.Web
dotnet user-secrets set "EmailSettings:Port"       "587"                --project Circle.Web
dotnet user-secrets set "EmailSettings:Username"   "<smtp-username>"    --project Circle.Web
dotnet user-secrets set "EmailSettings:Password"   "<smtp-password>"    --project Circle.Web

# Optional external sign-in (repeat for Auth:GitHub and Auth:Facebook)
dotnet user-secrets set "Auth:Google:ClientId"     "<client-id>"        --project Circle.Web
dotnet user-secrets set "Auth:Google:ClientSecret" "<client-secret>"    --project Circle.Web
```

OAuth callback paths: `/signin-google`, `/signin-github`, `/signin-facebook`.

### 3. Create the database

> **Important:** the committed migrations do **not** create the `AuditLogs` and `SiteSettings` tables. Both are part of `AppDbContext`, but the migration that adds them was never committed, and the model snapshot does not include them. Add that migration locally before updating the database, as [`ADMIN_PANEL.md`](ADMIN_PANEL.md) describes.

```bash
# from the repository root
dotnet ef migrations add AddAdminPanel --project Wegoo.Infrastructure --startup-project Circle.Web
# review the generated migration: it should only create AuditLogs and SiteSettings
dotnet ef database update --project Wegoo.Infrastructure --startup-project Circle.Web
```

The migrations seed the `Admin` and `Member` roles, a default administrator, sample member accounts and sample posts. Their credentials are not published here. Register your own account (this needs working SMTP for e-mail confirmation), or ask the maintainer.

### 4. Run

```bash
dotnet run --project Circle.Web --launch-profile http    # http://localhost:5555
# or
dotnet run --project Circle.Web --launch-profile https   # https://localhost:5566
```

Members are redirected to `/` after sign-in, and members of the Admin role to `/Admin`. To give someone panel access, open **Admin > Roles & permissions**, create a role, tick its permissions, and assign it under **Admin > Users**.

---

## Testing and demo results

There is **no automated test project** in the solution. The results below come from scripted checks against the running development application on 22 and 23 December 2026. Demo data was created through the application's own endpoints (real sign-in form, antiforgery tokens). In the second round, SQL was also used to spread the dates of the new rows over several days. The latest results are in the [testing report](docs/Testing-Report.md); earlier reports are in [`docs/testing/`](docs/testing/).

### Seeded demo data

The first round added the rows below. The pre-existing data (20 users, 15 original posts and 1 existing report) was preserved and is **not** included.

| Item | Count | Notes |
|---|---:|---|
| Demo accounts used | 16 | 1 administrator + 15 members (existing accounts; no users created) |
| Posts | 160 | 10 per account; Egyptian Arabic, English and mixed; one persona per account |
| Posts with an image | 17 | Built from 11 distinct source images. Each upload is stored as a new file, so 17 image files |
| Stories | 25 | Every demo account has 1 or 2. 22 created by script, 3 through the browser UI; 9 distinct source images |
| Likes | 324 | |
| Comments | 74 | |
| Favourites | 30 | |
| Friend requests | 24 | 18 accepted, 2 rejected, 4 pending |
| Reports | 8 | On 3 posts (spam, inappropriate, harassment) |
| Posts in the admin report queue | 4 | The 3 demo posts plus 1 post reported before the demo |
| Soft-deleted posts | 2 | Deleted by an admin |
| Private posts | 4 | 2 made private by an admin, 2 by their owners |
| Notifications generated | 592 | Created by the application as a side effect |
| Audit log entries | 12 | Role changes, permission update, dismiss, delete, restore, privacy changes |

A second round on 23 December added 8 members, 28 posts, 50 comments, 220 likes, 42 favourites, 20 friend requests, 10 reports and 24 stories. Current totals:

| Users | Posts | Comments | Likes | Favourites | Friendships | Reports | Stories | Notifications |
|---:|---:|---:|---:|---:|---:|---:|---:|---:|
| 28 | 203 | 195 | 614 | 75 | 37 | 19 | 49 | 1257 |

The [database population report](docs/Database-Population-Report.md) covers all 23 tables, before and after. The demo data and its scripts exist only on the development machine: a fresh clone starts with the accounts and posts from the migrations.

First-round images were chosen from a prepared folder. Files the application rejects (`.webp`, over 3 MB), duplicates, watermarked images, photos of real public figures and personal photos of identifiable private people were excluded.

### Verification matrix

| Area | Status | Evidence |
|---|---|---|
| Build (`dotnet build Wegoo.sln`) | Passed: 0 errors, 188 warnings | Warnings are pre-existing (mostly nullable-reference warnings); none come from the Stories fix |
| Sign-in for 16 accounts, identity checked after each | Tested successfully | 0 failed attempts, no lockouts |
| Feed visibility (private, hidden, deleted) | Tested successfully | Feed and profile per viewer |
| Create post (text, image), hashtags | Tested successfully | 160 posts; hashtags extracted (12 in the database afterwards) |
| Stories: create, view; own story right after *Add Story* | Tested successfully | 32/32 HTTP checks (16 accounts × login and refresh), browser checks for 5 accounts, 3 uploads through the UI. The bug was reproduced first, with the original view |
| Likes, comments, favourites, reports, hide post | Tested successfully | Rows and notifications checked |
| Friend requests: send, accept, reject | Tested successfully | 18 friendships, 2 rejected, 4 pending |
| Roles: promote to Admin, create Moderator, assign | Tested successfully | Through the admin UI; audited |
| Permission matrix (Admin, Moderator, Member) | Tested successfully | Moderator allowed on Dashboard, Reports, Posts, Comments, Stories; denied on Users, Roles, Audit, Settings, Announcements, Hashtags; Member denied the whole area |
| Dismiss reports, delete post, restore post, audit entries | Tested successfully | See the moderation table in the seeding report |
| Mobile layout (390 px) | Tested successfully | No horizontal overflow |
| Favourites: open, remove, save again, empty state, mobile | Tested successfully | Browser checks compared with the database |
| Live SignalR delivery to an open browser | Tested successfully | Badge went up without a reload when another member commented |
| Ban and unban, delete own comment, settings message, announcement | Tested successfully | A banned member could not sign in; admin actions were audited |
| E-mail confirmation, password reset, external sign-in | **Not tested** | Outgoing mail was turned off during testing |
| 5-report auto-hide | Tested successfully | A post with 5 reports is not in the feed |
| Edit post, remove friend, delete story, maintenance mode | **Not executed** | Implemented; left alone to protect demo data |

---

## Security considerations and known issues

Wegoo is a portfolio and learning project and **has not had a formal security audit**. Some authorization and privacy edge cases remain under review, so do not treat the current authorization checks as complete or deploy the application with real user data before they are addressed.

Known issues found during testing:

- **Report counter after restore**: restoring a deleted post keeps its previous report count, so later reports can reach the auto-hide threshold sooner than expected.
- **Search**: the search box in the header is not implemented.
- **Login page**: it requests notifications while signed out, which logs a harmless 401 in the browser console.
- **Right-to-left text**: outside the favourites page, Arabic posts are not rendered with RTL direction, so punctuation can appear on the wrong side.
- **Story badge**: the "multiple stories" badge disappears after uploading a story, until the page is reloaded.
- **No story captions**: stories are image-only.
- **Login landing page**: users who only have a custom staff role (such as Moderator) land on the member home page after sign-in, and open the panel at `/Admin`.
- **Admin view of private posts** is inconsistent: they appear in the feed but not on other users' profiles.
- **Migrations**: the admin-panel tables have no committed migration (see [Getting started](#3-create-the-database)).

---

## Future improvements

These are planned or suggested changes, not current features:

- **Authorization and input hardening**: a systematic review of ownership, visibility and request-validation checks across member features, followed by an external security review.
- **Moderation**: reset or recompute the report counter on restore; a clearer report state model.
- **Automated tests**: an integration-test project (`WebApplicationFactory` with a test database) covering authorization, moderation and the story ordering rule.
- **Feed pagination** and query optimisation (the feed currently loads every visible post with its relations).
- **SignalR reconnection** (`withAutomaticReconnect`) and connection-state feedback.
- **RTL support** (`dir="auto"` on user-generated text).
- **Search** for posts and people.
- **Story badge** consistency after upload.
- **Story captions** and a cleanup job for expired stories.
- **Migrations**: commit the admin-panel migration so a fresh clone builds the full schema.
- **Logging and monitoring**, health checks and deployment configuration (no production deployment exists today).

---

## Further documentation

| Document | Contents |
|---|---|
| [`docs/architecture/SYSTEM_ARCHITECTURE.md`](docs/architecture/SYSTEM_ARCHITECTURE.md) | Projects, components, middleware pipeline, request lifecycles, authorization internals, client modules |
| [`docs/architecture/DATABASE_DESIGN.md`](docs/architecture/DATABASE_DESIGN.md) | Entity catalogue, four ER diagrams, delete behaviour, indexes, transactions, migrations |
| [`docs/architecture/NOTIFICATION_FLOW.md`](docs/architecture/NOTIFICATION_FLOW.md) | SignalR hub, event types, lifecycle and sequence diagrams |
| [`ADMIN_PANEL.md`](ADMIN_PANEL.md) | How to add an admin module and its permissions |
| [`docs/Favorites-UI-Redesign.md`](docs/Favorites-UI-Redesign.md) | Favourites page: problems, changes, files, screenshots |
| [`docs/Database-Population-Report.md`](docs/Database-Population-Report.md) | All 23 tables, before and after, and how the data was added |
| [`docs/Testing-Report.md`](docs/Testing-Report.md) | Latest build and workflow results, known issues |
| [`docs/Video-Demo-Guide.md`](docs/Video-Demo-Guide.md) | Accounts, steps and records for recording a demo |
| [`docs/testing/`](docs/testing/) | Earlier reports: Stories fix, seeding, demo guide |

---

## Author

**Mohammed Abdelaleem** · [GitHub](https://github.com/mohammedabdelaleem) · [LinkedIn](https://www.linkedin.com/in/mohammed-abd-el-aleem-b100992a3/) · mohammedabdelaleem20@gmail.com
