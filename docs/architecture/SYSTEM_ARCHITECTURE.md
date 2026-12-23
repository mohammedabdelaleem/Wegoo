# Wegoo — System Architecture

Wegoo is a server-rendered **ASP.NET Core 9 MVC** application. Pages are Razor views. Interactive parts (likes, comments, stories, friend requests, notifications) use jQuery AJAX calls that return JSON or Razor partial views. Real-time notifications arrive over **SignalR**. Data is stored in **SQL Server** through **Entity Framework Core 9**, and accounts are managed by **ASP.NET Core Identity**.

It is a single deployable web application, not a SPA and not a set of microservices. The solution is split into five projects that separate the web layer, contracts, domain types, infrastructure and shared helpers.

---

## 1. Solution structure

```text
Wegoo.sln
├── Circle.Web/                 → project "Wegoo.Web" (the only executable)
│   ├── Program.cs              HTTP pipeline, routes, SignalR hub mapping
│   ├── DependencyInjection.cs  Identity, cookie, DB, external logins, Mapster, services
│   ├── Controllers/            Member-facing MVC controllers (Home, Post, Story, Comment, Friends, …)
│   ├── ViewComponents/         Hashtags ("Trends for you"), SuggestedFriends
│   ├── ViewModels/             Form and page models
│   ├── Mapping/                Mapster configuration
│   ├── Views/                  Razor views and partials (_SinglePost, _Stories, _Notifications, …)
│   ├── Areas/Admin/            Admin panel: controllers, modules, permission infrastructure, views
│   └── wwwroot/                css, js (jQuery modules), lib (Bootstrap, jQuery, Chart.js), Uploads/
├── Wegoo.Application/          Repository and Unit of Work interfaces
├── Wegoo.Domain/               Entities and DTOs
├── Wegoo.Infrastructure/       AppDbContext, entity configurations, migrations,
│                               repositories, services, SignalR hub
└── Wegoo.Utilities/            Constants (roles, notification types, regex), claims and other extensions
```

Project references:

```mermaid
flowchart LR
    Web["Wegoo.Web<br/>(Circle.Web)"] --> Infra[Wegoo.Infrastructure]
    Web --> Util[Wegoo.Utilities]
    Infra --> App[Wegoo.Application]
    Infra --> Util
    App --> Dom[Wegoo.Domain]
    App --> Util
    Util --> Dom
```

This is a **layered** solution. The web project references the infrastructure project directly, and infrastructure services are registered and injected as concrete classes behind interfaces. It is not a strict Clean or Onion Architecture: for example, `Wegoo.Infrastructure` contains the SignalR hub, and the admin services live in infrastructure rather than in an application layer.

---

## 2. Runtime architecture

```mermaid
flowchart TB
    subgraph Browser
        HTML["Razor-rendered HTML<br/>Bootstrap 5"]
        JQ["jQuery modules<br/>post.js, PostActions.js, story.js,<br/>friendship.js, notifications.js"]
        SRC["SignalR JS client<br/>realtime-notification.js"]
    end

    subgraph WebApp["ASP.NET Core 9 (Wegoo.Web)"]
        MW["Middleware pipeline<br/>static files, routing, authentication,<br/>authorization, session, maintenance mode"]
        MC["Member controllers<br/>Home, Post, Story, Comment, Report,<br/>Friends, Follow, Notification, Account, Auth"]
        AC["Admin area controllers<br/>AdminControllerBase + HasPermission"]
        VW["Razor views, partials,<br/>view components"]
        HUB["NotificationsHub<br/>/notificationHub"]
    end

    subgraph Infra["Wegoo.Infrastructure"]
        SVC["Services<br/>PostService, FriendshipService, FollowService,<br/>NotificationService, FileService, EmailService"]
        ASVC["Admin services<br/>AdminContentService, AdminUserService,<br/>AdminRoleService, AdminPermissionService,<br/>AuditService, SettingsService, AnnouncementService"]
        UOW["UnitOfWork + repositories"]
        DB["AppDbContext<br/>EF Core 9"]
        ID["ASP.NET Core Identity<br/>UserManager, SignInManager, RoleManager"]
    end

    SQL[("SQL Server")]
    FS[("wwwroot/Uploads<br/>Posts, Stories, Users")]
    SMTP[["SMTP server"]]
    OAUTH[["Google, GitHub, Facebook"]]

    HTML -- "page requests, form posts" --> MW
    JQ -- "AJAX (JSON or partial HTML)" --> MW
    SRC <-->|"WebSocket or fallback transport"| HUB
    MW --> MC
    MW --> AC
    MC --> VW
    AC --> VW
    MC --> SVC
    MC --> UOW
    MC --> ID
    AC --> ASVC
    SVC --> UOW
    SVC --> DB
    ASVC --> DB
    UOW --> DB
    ID --> DB
    DB --> SQL
    SVC -- "IHubContext.Clients.User" --> HUB
    ASVC -- "announcements" --> HUB
    SVC --> FS
    SVC --> SMTP
    ID --> OAUTH
```

### Component responsibilities

| Component | Responsibility |
|---|---|
| **Razor views and partials** | Render pages on the server. Partials such as `_SinglePost`, `_SingleStory`, `_CommentsPostContainer` and `_Notifications` are also returned to AJAX calls, so the browser can swap HTML fragments without a full reload |
| **jQuery modules** (`wwwroot/js`) | Send AJAX requests for likes, favourites, comments, edits, reports, stories and friend actions. Each module updates the DOM it owns |
| **Member controllers** | Thin MVC controllers. Feature controllers require a signed-in user; `AuthController` serves the anonymous sign-in and registration pages. They read the current user from claims or from `BaseController.CurrentUser` and call services or the Unit of Work |
| **Admin area** | Controllers derive from `AdminControllerBase`, which applies `[Area("Admin")]`, `[Authorize(Policy = "AdminAccess")]` and `[AutoValidateAntiforgeryToken]`. Each action adds `[HasPermission("…")]` |
| **Admin module system** | Each `IAdminModule` class in `Areas/Admin/Modules` declares a key, title, icon, sidebar section, controller, permissions, settings and dashboard widgets. Modules are discovered by reflection at startup (`AddAdminPanel`), and the sidebar and role editor are built from them |
| **Services** (`Wegoo.Infrastructure/Services`) | Business logic: posts and hashtags, friendships and follows, notifications, file uploads, e-mail, and admin operations with audit logging |
| **Unit of Work and repositories** | `UnitOfWork` exposes generic repositories for posts, likes, comments, favourites, reports, hidden posts, stories, hashtags and post-hashtags. `CompleteAsync()` calls `SaveChangesAsync` once |
| **AppDbContext** | EF Core context derived from `IdentityDbContext<ApplicationUser>`. Holds domain, notification, audit and settings sets |
| **NotificationsHub** | An empty SignalR hub mapped at `/notificationHub`. Services push through `IHubContext<NotificationsHub>` to `Clients.User(userId)` |
| **FileService** | Saves uploads under `wwwroot/Uploads/{Posts,Stories,Users}` with GUIDv7 file names. It validates the extension and size |
| **EmailService** | Sends e-mail with `System.Net.Mail.SmtpClient`, configured from `EmailSettings` |
| **MaintenanceModeMiddleware** | When maintenance mode is on (Admin > Settings), it returns a 503 page to everyone without admin access. `/Admin`, `/Auth` and `/notificationHub` stay reachable |

Some controllers use the Unit of Work directly (for example `ReportController`, `CommentController` and parts of `PostController`), while others go through a service. Both styles exist in the code base.

---

## 3. HTTP pipeline

The order in `Program.cs`:

1. Exception handler and HSTS (outside Development)
2. `UseStatusCodePagesWithReExecute("/Home/NotFound")`
3. `UseHttpsRedirection`
4. `UseStaticFiles` (with an extra `.avif` content-type mapping)
5. `UseRouting`
6. `UseAuthentication` and `UseAuthorization`
7. `UseSession`
8. `MaintenanceModeMiddleware`
9. Routes: `{area:exists}/{controller=Home}/{action=Index}/{id?}`, then the default route
10. `MapHub<NotificationsHub>("/notificationHub")`

---

## 4. Request lifecycles

### 4.1 Full page: the home feed

```mermaid
sequenceDiagram
    autonumber
    participant B as Browser
    participant H as HomeController.Index
    participant U as UnitOfWork
    participant DB as SQL Server
    participant V as Home/Index.cshtml

    B->>H: GET /  (auth cookie)
    H->>U: HiddenPost.GetAllAsync(userId)
    U->>DB: SELECT hidden post ids
    H->>U: Post.GetAllAsync(visibility filter, includes)
    U->>DB: SELECT posts + user, likes, favourites, comments
    H->>U: Story.GetQueryable() (last 24 h)
    U->>DB: SELECT active stories + user
    H->>H: Group stories by user
    H->>V: HomeVM { Posts, Stories }
    V->>V: _Stories orders the signed-in user's group first
    V-->>B: HTML
```

The feed has no pagination: every visible post is loaded with its likes, favourites and comments.

### 4.2 AJAX interaction: liking a post

```mermaid
sequenceDiagram
    autonumber
    participant JS as PostActions.js
    participant C as PostController.TogglePostLike
    participant S as PostService
    participant N as NotificationService
    participant DB as SQL Server
    participant HUB as SignalR
    participant A as Post author's browser

    JS->>C: POST PostId, PostUserId
    C->>S: TogglePostLikeAsync
    S->>DB: insert or delete Like (PK UserId+PostId)
    alt a like was added
        C->>N: SendNotificationAsync(type "Like")
        N->>DB: INSERT Notification
        N->>HUB: Clients.User(author).SendAsync("newNotification")
        HUB-->>A: newNotification payload
    end
    C-->>JS: JSON / partial for the like button
```

### 4.3 Admin action: deleting a reported post

```mermaid
sequenceDiagram
    autonumber
    participant B as Admin browser
    participant R as Admin ReportsController
    participant P as Authorization (AdminAccess + HasPermission)
    participant S as AdminContentService
    participant AU as AuditService
    participant DB as SQL Server

    B->>R: POST delete (antiforgery token)
    R->>P: AdminAccess, then the action's HasPermission policy
    P-->>R: allowed (Admin role, or a role claim granting the permission)
    R->>S: SetPostDeletedAsync(postId, true)
    S->>DB: UPDATE Reports SET IsDeleted = 1 (open reports)
    S->>DB: UPDATE Posts SET IsDeleted = 1
    S->>AU: LogAsync("Posts", "Delete", "Post", id, snippet)
    AU->>DB: INSERT AuditLogs
    R-->>B: redirect + success banner (TempData)
```

---

## 5. Authentication and authorization

### Authentication

- **ASP.NET Core Identity** with `ApplicationUser` and `ApplicationRole`. Data is stored by `AddEntityFrameworkStores<AppDbContext>()`, and default token providers handle e-mail confirmation and password reset.
- **Cookie**: named `Cookie`, HttpOnly, 7-day sliding expiration. The login path is `/Auth/Login` and the access-denied path is `/Auth/AccessDenied`.
- **Identity options**: unique e-mail, minimum password length 8, confirmed e-mail required to sign in, and lockout for 5 minutes after 3 failed attempts.
- **External logins**: Google, GitHub (`AspNet.Security.OAuth.GitHub`) and Facebook, with callback paths `/signin-google`, `/signin-github` and `/signin-facebook`. Client ids come from configuration.
- **Claims**: `ApplicationClaimsPrincipalFactory` adds the user's full name and image name to the cookie principal, so views and notifications can use them without a database query.
- After login, `AuthController.Login` sends members of the Admin role to `/Admin` and everyone else to `/`.

### Authorization

```mermaid
flowchart TD
    Req[Incoming request] --> Auth{Authenticated?}
    Auth -- no --> Login["Redirect to /Auth/Login"]
    Auth -- yes --> Area{Admin area?}
    Area -- no --> Member["[Authorize] member controller<br/>(any signed-in user)"]
    Area -- yes --> Access{"AdminAccess policy<br/>Admin role, or roles granting at least 1 permission"}
    Access -- no --> Denied["Redirect to /Auth/AccessDenied"]
    Access -- yes --> Perm{"HasPermission('x.y')<br/>Admin role, or a role claim permission = x.y"}
    Perm -- no --> Denied
    Perm -- yes --> Action[Run the admin action]
```

- `HasPermissionAttribute("reports.view")` sets the policy name `perm:reports.view`.
- `AdminPolicyProvider` builds the policy on demand. It requires an authenticated user and adds a `PermissionRequirement`.
- `PermissionHandler` and `AdminAccessHandler` call `AdminPermissionService`. It reads the role names from the user's role claims and loads each role's `permission` claims from `AspNetRoleClaims`, cached for 2 minutes per role (`InvalidateRole` clears the cache after edits). Members of the built-in Admin role pass every check.
- There are 21 permission keys, defined in `Areas/Admin/Infrastructure/Perm.cs`: `dashboard.view`, `users.view`, `users.ban`, `users.roles`, `users.delete`, `roles.view`, `roles.manage`, `posts.view`, `posts.moderate`, `reports.view`, `reports.resolve`, `comments.view`, `comments.delete`, `stories.view`, `stories.delete`, `hashtags.view`, `hashtags.delete`, `announcements.send`, `audit.view`, `settings.view` and `settings.manage`.
- Safety rules in `AdminUserService` and `AdminRoleService`:
  - Only an Admin can grant or remove the Admin role.
  - The last administrator cannot lose the role.
  - Administrators cannot be deleted.
  - The built-in roles cannot be deleted, and nobody can delete a role they belong to.
  - The Admin role's permissions cannot be edited.

Member-side features check ownership inside the actions and services, for example `post.UserId == user.Id` before an edit or delete. They do not use a policy for this.

---

## 6. Client-side architecture

| File | Role |
|---|---|
| `PostActions.js` | Create and edit posts (`CreatePost`, `EditPost`); like, favourite, report, toggle privacy; add, load and remove comments; open post details |
| `post.js` | Image preview for the create-post file input |
| `deleteItem.js` | Delete your own post, or hide someone else's (`RemoveHidePost`) |
| `userprofile.js` | Change profile image, profile info and password |
| `story.js` | Uploads a story with `FormData`, inserts the returned `_SingleStory` partial right after the Add Story card, and opens the story carousel |
| `friendship.js`, `follow.js` | Friend requests (send, accept, reject, remove), and follow or unfollow |
| `notifications.js` | Opens the notification menu, marks items as read, and opens the post or story that a notification refers to |
| `realtime-notification.js` | Creates the SignalR connection and renders incoming `newNotification` events |
| `admin.js` | Admin panel helpers |
| Libraries | jQuery 3.7.1, Bootstrap 5.3, Bootstrap Icons, Chart.js 2.9.4 (admin dashboard chart), SweetAlert2, Toastr, Font Awesome, the SignalR JavaScript client |

---

## 7. File uploads

`FileService.UploadImageAsync`:

1. Accepts the extensions `.jpg`, `.jpeg`, `.png`, `.avif` and `.heic`. The comparison is case-sensitive, so `.JPG` is rejected.
2. Rejects empty files and files over 3 MB (3,145,728 bytes).
3. Writes to `wwwroot/Uploads/<folder>/<GUIDv7><ext>` and can delete a replaced file (it never deletes the default `profile.jpg`).
4. Returns an empty string when validation fails.

The controllers also check `ContentType.Contains("image")`. Neither layer inspects the file content, such as magic bytes.

---

## 8. Admin panel modules

| Module | Controller | Permissions |
|---|---|---|
| Dashboard | `HomeController` | `dashboard.view` |
| Users | `UsersController` | `users.view`, `users.ban`, `users.roles`, `users.delete` |
| Roles & permissions | `RolesController` | `roles.view`, `roles.manage` |
| Posts | `PostsController` | `posts.view`, `posts.moderate` |
| Reports | `ReportsController` | `reports.view`, `reports.resolve` |
| Comments | `CommentsController` | `comments.view`, `comments.delete` |
| Stories | `StoriesController` | `stories.view`, `stories.delete` |
| Hashtags | `HashtagsController` | `hashtags.view`, `hashtags.delete` |
| Announcements | `AnnouncementsController` | `announcements.send` |
| Audit log | `AuditController` | `audit.view` |
| Settings | `SettingsController` | `settings.view`, `settings.manage` |

The dashboard widgets are view components (`AdminOverviewStats`, `AdminGrowthChart`, `AdminTopHashtags`, `AdminRecentUsers`, `AdminRecentActivity`). Page size and maintenance mode are stored in `SiteSettings` through `SettingsService`.

---

## 9. Known architectural limitations

- No feed pagination. The home query loads all visible posts with their related collections.
- Expired stories are filtered out by query (`CreatedDate >= now - 24h`). No cleanup job deletes them (the code has a `todo`).
- The SignalR client does not enable automatic reconnection (`withAutomaticReconnect()` is commented out).
- There is no automated test project in the solution. Verification so far has been manual, scripted against the running application (see `docs/testing/`).
