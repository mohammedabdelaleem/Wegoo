# Wegoo — Database Design

This document describes the relational model behind Wegoo. It was written from the source code, not from older notes:

- `Wegoo.Domain/Entities/*.cs` (entity classes)
- `Wegoo.Infrastructure/Persistance/AppDbContext.cs`
- `Wegoo.Infrastructure/Persistance/EntitiesConfigurations/*.cs` (Fluent API)
- `Wegoo.Infrastructure/Migrations/AppDbContextModelSnapshot.cs`, which holds the final keys, indexes and delete behaviours EF Core computed

Column names below are the real property names, including the existing spellings `ReciverId`, `RecieverId` and `NrOfReports`.

---

## 1. Overview

| Item | Value |
|---|---|
| Database engine | SQL Server, through `Microsoft.EntityFrameworkCore.SqlServer` 9.0 |
| Context | `AppDbContext : IdentityDbContext<ApplicationUser>` |
| Approach | Code first, Fluent API configurations loaded with `ApplyConfigurationsFromAssembly` |
| Identity keys | `string` keys built from `Guid.CreateVersion7()` (time-ordered GUIDs), max length 255 |
| Domain keys | `int` identity columns, except the composite-key join tables |
| Seed data | Roles, users, user-role links and sample posts are seeded with `HasData` in the configurations |

### Base classes

Most domain entities inherit `BaseEntity`:

| Column | Type | Notes |
|---|---|---|
| `Id` | `int` | Primary key, unless a configuration sets a composite key |
| `CreatedBy` | `nvarchar(80)` | Display name of the creator. `GenericRepository.SaveAsync` sets it |
| `CreatedDate` | `datetime2` | UTC. `SaveAsync` sets it when `Id == 0` |
| `UpdatedBy`, `UpdatedDate` | nullable | Set on updates |

`AuditLog` and `SiteSetting` do not inherit `BaseEntity`.

---

## 2. Entity catalogue

| Entity (table) | Key | Purpose |
|---|---|---|
| `ApplicationUser` (`AspNetUsers`) | `Id` | Identity user, plus `FullName`, `ImageName`, `Bio`, `IsDisabled`, `CreatedAt` |
| `ApplicationRole` (`AspNetRoles`) | `Id` | Identity role, plus `IsDefault`, `IsDeleted`, `CreatedAt`. Stored with a `Discriminator` column (see §6) |
| `AspNetUserRoles` | `UserId, RoleId` | Standard Identity user ↔ role link |
| `AspNetRoleClaims` | `Id` | Standard Identity role claims. Admin **permissions** are stored here with claim type `permission` |
| `Post` (`Posts`) | `Id` | Text and/or image post. `IsPrivate`, `IsDeleted` (soft delete), `NrOfReports` |
| `Comment` (`Comments`) | `Id` | Comment on a post |
| `Like` (`Likes`) | `UserId, PostId` | One like per user per post |
| `Favourite` (`Favourites`) | `UserId, PostId` | One bookmark per user per post |
| `Report` (`Reports`) | `UserId, PostId` | A user's report of a post. `Reason` (free text, max 500) and `IsDeleted` (closed) |
| `HiddenPost` (`HiddenPosts`) | `Id` | "Hide this post for me". Plain `UserId`/`PostId` columns, with no foreign keys |
| `Hashtag` (`Hashtags`) | `Id` | Lower-cased tag `Title` and a usage `Count` |
| `PostHashtag` (`PostHashtags`) | `HashtagId, PostId` | Many-to-many link between posts and hashtags |
| `Story` (`Stories`) | `Id` | Image story. Active for 24 hours after `CreatedDate` |
| `FriendshipRequest` (`FriendshipRequests`) | `Id` | `SenderId` → `ReciverId`, `Status` (`Pending`, `Accepted`, `Rejected`) |
| `Friendship` (`Friendships`) | `Id` | An accepted friendship: one row per pair |
| `Follow` (`Follows`) | `Id` | `FollowerId` follows `FollowingId` |
| `Notification` (`Notifications`) | `Id` | Persisted notification. Plain user, post and story id columns, with no foreign keys |
| `AuditLog` (`AuditLogs`) | `long Id` | One row per admin action. Has no foreign keys on purpose |
| `SiteSetting` (`SiteSettings`) | `Key` | Key/value settings edited in the admin panel |

Composite-key entities (`Like`, `Favourite`, `Report`, `PostHashtag`) still inherit the `Id` column from `BaseEntity`. In those tables it is an ordinary `int` column, not the key.

---

## 3. ER diagrams

The model is split into four diagrams so each one stays readable. Every relationship shown is a real foreign key in the model snapshot. Lines between `Notification` or `HiddenPost` and users or posts would be misleading, because those tables hold plain id columns with no foreign keys. They are drawn without relationships.

### 3.1 Social graph

```mermaid
erDiagram
    ApplicationUser ||--o{ FriendshipRequest : "sends (SenderId)"
    ApplicationUser ||--o{ FriendshipRequest : "receives (ReciverId)"
    ApplicationUser ||--o{ Friendship : "sender (SenderId)"
    ApplicationUser ||--o{ Friendship : "receiver (ReciverId)"
    ApplicationUser ||--o{ Follow : "follower (FollowerId)"
    ApplicationUser ||--o{ Follow : "followed (FollowingId)"

    ApplicationUser {
        string Id PK
        string FullName
        string ImageName
        string Bio
        bool IsDisabled
        datetime CreatedAt
    }
    FriendshipRequest {
        int Id PK
        string SenderId FK
        string ReciverId FK
        string Status
        datetime CreatedDate
    }
    Friendship {
        int Id PK
        string SenderId FK
        string ReciverId FK
        datetime CreatedDate
    }
    Follow {
        int Id PK
        string FollowerId FK
        string FollowingId FK
    }
```

### 3.2 Posts and interactions

```mermaid
erDiagram
    ApplicationUser ||--o{ Post : writes
    ApplicationUser ||--o{ Comment : writes
    ApplicationUser ||--o{ Like : gives
    ApplicationUser ||--o{ Favourite : saves
    ApplicationUser ||--o{ Story : publishes
    Post ||--o{ Comment : has
    Post ||--o{ Like : has
    Post ||--o{ Favourite : has
    Post ||--o{ PostHashtag : tagged
    Hashtag ||--o{ PostHashtag : used_in

    ApplicationUser {
        string Id PK
        string FullName
    }
    Post {
        int Id PK
        string UserId FK
        string Content
        string ImgName
        bool IsPrivate
        bool IsDeleted
        int NrOfReports
        datetime CreatedDate
    }
    Comment {
        int Id PK
        string UserId FK
        int PostId FK
        string Content
    }
    Like {
        string UserId PK, FK
        int PostId PK, FK
    }
    Favourite {
        string UserId PK, FK
        int PostId PK, FK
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
    Story {
        int Id PK
        string UserId FK
        string ImgName
        datetime CreatedDate
    }
```

### 3.3 Moderation and notifications

```mermaid
erDiagram
    ApplicationUser ||--o{ Report : files
    Post ||--o{ Report : receives

    Report {
        string UserId PK, FK
        int PostId PK, FK
        string Reason
        bool IsDeleted "closed report"
    }
    HiddenPost {
        int Id PK
        string UserId "no FK"
        int PostId "no FK"
    }
    Notification {
        int Id PK
        string Type
        string Message
        string RecieverId "no FK"
        string SenderId "no FK"
        string SenderFullName
        string SenderImageName
        bool IsRead
        int PostId "nullable, no FK"
        int StoryId "nullable, no FK"
    }
    AuditLog {
        long Id PK
        datetime CreatedAt
        string ActorId "no FK"
        string ActorName
        string Module
        string Action
        string EntityType
        string EntityId
        string Details
        string IpAddress
    }
    SiteSetting {
        string Key PK
        string Value
        datetime UpdatedAt
        string UpdatedBy
    }
```

### 3.4 Identity and permissions

```mermaid
erDiagram
    ApplicationUser ||--o{ AspNetUserRoles : has
    ApplicationRole ||--o{ AspNetUserRoles : grants
    ApplicationRole ||--o{ AspNetRoleClaims : "holds permissions"
    ApplicationUser ||--o{ AspNetUserLogins : "external logins"
    ApplicationUser ||--o{ AspNetUserClaims : has
    ApplicationUser ||--o{ AspNetUserTokens : has

    ApplicationUser {
        string Id PK
        string Email
        string UserName
        bool EmailConfirmed
        int AccessFailedCount
        datetime LockoutEnd
    }
    ApplicationRole {
        string Id PK
        string Name
        bool IsDefault
        bool IsDeleted
        string Discriminator
    }
    AspNetUserRoles {
        string UserId PK, FK
        string RoleId PK, FK
    }
    AspNetRoleClaims {
        int Id PK
        string RoleId FK
        string ClaimType "permission"
        string ClaimValue "e.g. reports.view"
    }
    AspNetUserLogins {
        string LoginProvider PK
        string ProviderKey PK
        string UserId FK
    }
    AspNetUserClaims {
        int Id PK
        string UserId FK
    }
    AspNetUserTokens {
        string UserId PK, FK
        string LoginProvider PK
        string Name PK
    }
```

---

## 4. Relationships and delete behaviour

`AppDbContext.OnModelCreating` first switches every cascading foreign key found by convention to `Restrict`. It then applies the configuration classes, and some of them set their own behaviour. The final behaviour recorded in the model snapshot is:

| Dependent → principal | FK | On delete |
|---|---|---|
| `Post` → `ApplicationUser` | `UserId` | Restrict |
| `Comment` → `ApplicationUser` | `UserId` | **Cascade** (`ApplicationUserConfigurations`) |
| `Comment` → `Post` | `PostId` | Restrict |
| `Like` → `Post` | `PostId` | **Cascade** (`PostConfigurations`) |
| `Like` → `ApplicationUser` | `UserId` | Restrict |
| `Favourite` → `Post` / `ApplicationUser` | `PostId` / `UserId` | Restrict / Restrict |
| `Report` → `Post` | `PostId` | No action |
| `Report` → `ApplicationUser` | `UserId` | Restrict |
| `PostHashtag` → `Post` / `Hashtag` | `PostId` / `HashtagId` | Restrict / Restrict |
| `Story` → `ApplicationUser` | `UserId` | Restrict |
| `Friendship`, `FriendshipRequest` → sender | `SenderId` | **Cascade** |
| `Friendship`, `FriendshipRequest` → receiver | `ReciverId` | No action (SQL Server rejects two cascade paths to the same table) |
| `Follow` → follower / following | `FollowerId` / `FollowingId` | Restrict / Restrict |
| Identity tables → user / role | — | Cascade (Identity defaults) |

Because most paths are `Restrict`, deleting a user or post cannot silently remove a large graph of rows. `AdminUserService` deletes a user explicitly, removing dependants step by step inside a transaction (see §7).

---

## 5. Indexes and constraints

| Table | Index | Unique | Why |
|---|---|---|---|
| `Likes` | PK `(UserId, PostId)` + index `(UserId, PostId)` | Yes | At most one like per user per post |
| `Favourites` | PK `(UserId, PostId)` + index `(UserId, PostId)` | Yes | At most one bookmark per user per post |
| `Reports` | PK `(UserId, PostId)` + index `(UserId, PostId)` | Yes | At most one report row per user per post (see the note below) |
| `PostHashtags` | PK `(HashtagId, PostId)` + index | Yes | A post is linked to a tag once |
| `AspNetUsers` | `NormalizedUserName` | Yes | Identity default |
| `AspNetRoles` | `NormalizedName` | Yes | Identity default |
| `Friendships`, `FriendshipRequests` | `(SenderId, ReciverId)` | No | Fast "are A and B related?" lookups |
| `Follows` | `(FollowerId, FollowingId)` | No | Lookup |
| `HiddenPosts` | `(UserId, PostId)` | No | Feed filtering per user |
| `AuditLogs` | `CreatedAt`; `(Module, CreatedAt)` | No | The audit page sorts and filters by time and module |

Points worth knowing:

- **`Hashtags.Title` has no unique index.** Uniqueness is enforced only in application code (`PostService.AddHashtagsAsync` looks up existing titles before inserting). Two concurrent posts introducing the same new tag could create duplicate rows.
- **Friendships are not unique per pair at the database level.** `FriendshipService` checks both directions (A→B and B→A) before inserting.
- **Report rows are closed, not deleted.** Dismissing reports or deleting a post sets `Report.IsDeleted = 1`. Because the key is `(UserId, PostId)`, a closed row still occupies that key. Code review suggests the same user filing a second report on the same post would conflict with it. This was not exercised at runtime.

---

## 6. Design decisions

### Soft delete and visibility on `Post`

`Post` has two independent flags:

- `IsDeleted`: a moderation or owner delete. The row stays in the table and an admin can restore it (`AdminContentService.SetPostDeletedAsync`).
- `IsPrivate`: the post is visible to its owner only. The home feed also shows private posts to members of the Admin role.

The home feed query (`HomeController.FillHomeVM`) shows a post when:

- for a member of the Admin role: the post is not deleted;
- for everyone else: the post is not deleted, is public or their own, is not in their `HiddenPosts`, and has `NrOfReports < 5` (`SharedData.MaxNumberOfReports`).

### Report counter

`Post.NrOfReports` is a denormalised counter. `ReportController.AddPostReport` increments it, and the feed uses it to hide heavily reported posts. Dismissing reports resets it to 0. Deleting or restoring a post does not change it.

### Hashtags as a counted many-to-many

`Hashtag.Count` is kept in step by `PostService` when posts are created, edited or deleted by their owner. Tags are extracted with the regular expression `#\w+`, lower-cased, with trailing punctuation trimmed. A tag whose count reaches 0 is removed.

### Notifications without foreign keys

`Notification` stores the sender's name and image name next to the sender id. The notification list can then be rendered without joins, and a notification keeps making sense after the sender changes their profile. Post and story ids are optional and have no foreign keys.

### Audit log without foreign keys

`AuditLog` intentionally has no foreign keys, as its class comment states. The history survives deletion of the user or record it refers to.

### Roles stored with a discriminator

`AppDbContext` derives from `IdentityDbContext<ApplicationUser>` and does not name the role type. Identity is registered with `ApplicationRole` in `DependencyInjection.cs`, so EF Core maps `ApplicationRole` as a subtype of `IdentityRole` with a `Discriminator` column in `AspNetRoles`. The local development database confirms the column exists.

---

## 7. Transactions

Explicit transactions are used in two places:

| Where | What is atomic |
|---|---|
| `FriendshipService.ManageFriendshipRequstAsync` | Updating the request status, creating the `Friendship` row and creating the automatic `Follow` (sender follows receiver) commit or roll back together |
| `AdminUserService` (permanent user delete) | All `ExecuteDeleteAsync` clean-up steps run in one transaction, inside an execution strategy |

Elsewhere, changes are saved with a single `SaveChangesAsync`, which EF Core wraps in its own transaction. Some admin operations make two separate round trips: `ExecuteUpdateAsync` to close reports, then `SaveChangesAsync` for the post. The audit row is saved by a further separate call. These steps are not one atomic unit.

---

## 8. Migrations: an important discrepancy

The repository contains five migrations under `Wegoo.Infrastructure/Migrations`:

```
20260610105655_Init
20260611223010_addedPostId_NotificationTbl
20260618084507_AddStoryIdToNotification
20260618091709_AddSenderIdToNotification
20260619092720_addingSoftDelete_ReportsTbl
```

`AuditLog` and `SiteSetting` are part of `AppDbContext`, but **no committed migration creates the `AuditLogs` or `SiteSettings` tables**, and the model snapshot does not contain them.

The local development database used for the demo has a sixth migration, `20261127121126_AddAdminPanel`, in `__EFMigrationsHistory`, and it has both tables. That migration file is not in the repository. `ADMIN_PANEL.md` tells developers to create it themselves with `dotnet ef migrations add AddAdminPanel`. The README's Getting Started section reflects this.
