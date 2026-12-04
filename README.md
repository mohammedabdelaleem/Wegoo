# Wegoo – Social Media Platform

A social networking web application built with **ASP.NET Core 9 MVC**, **Entity Framework Core**, **SQL Server** and **SignalR**. Members share posts and stories, build connections and receive live notifications, while administrators moderate reported content.

![.NET](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)
![SignalR](https://img.shields.io/badge/Real--time-SignalR-0A7BBB)

<!-- SCREENSHOTS -->

## Features

### Accounts and profile
- Registration with email confirmation, and password reset by email
- Sign-in with Google, GitHub or Facebook
- Passwords of at least 8 characters, unique emails, and a 5-minute lockout after 3 failed attempts
- Update profile details, profile picture and password

### Posts and stories
- Create, edit and delete posts, with image upload and soft delete
- Switch a post between public and private
- Hashtags with usage counts
- Hide posts from your own feed and report posts
- Image stories shown for 24 hours

### Interactions and connections
- Likes, comments and favourites, with a dedicated favourites page
- Send and manage friend requests, and remove friends
- Follow and unfollow members
- Friend suggestions with mutual friend counts
- Member profile pages
- Stored and live notifications, with read status

### Administration (`/Admin`)
- Dashboard statistics
- Report queue: review a post, delete it or dismiss its reports
- User management: change roles, lock or unlock, delete
- Role management

## Pages

| Page | Route | Access |
|---|---|---|
| Register / Login | `/Auth/Register`, `/Auth/Login` | Everyone |
| Home feed | `/` | Signed in |
| Friends | `/Friends` | Signed in |
| Favourites | `/Favourite` | Signed in |
| My account | `/Account` | Signed in |
| Admin dashboard | `/Admin` | Admin |
| Reports | `/Admin/Reports` | Admin |
| Users and roles | `/Admin/User`, `/Admin/Role` | Admin |

## Tech stack

| Area | Technology |
|---|---|
| Backend | C#, .NET 9, ASP.NET Core MVC |
| Data | Entity Framework Core 9, SQL Server, code-first migrations |
| Security | ASP.NET Core Identity, roles, external OAuth providers |
| Real time | SignalR |
| Mapping | Mapster |
| Frontend | Razor, HTML, CSS, Bootstrap, JavaScript, AJAX |

## Architecture

```text
Circle.Web/             Controllers, Razor views, view models, Admin area (Wegoo.Web)
Wegoo.Application/      Repository and Unit of Work interfaces
Wegoo.Domain/           Entities and DTOs
Wegoo.Infrastructure/   DbContext, configurations, repositories, services, SignalR hub, migrations
Wegoo.Utilities/        Constants and extension methods
```

**Patterns used:** Repository, Unit of Work, service layer, dependency injection and Fluent API entity configurations.

**Main entities:** ApplicationUser, Post, Story, Comment, Like, Favourite, Report, HiddenPost, Hashtag, PostHashtag, Friendship, FriendshipRequest, Follow and Notification.

## How notifications work

```mermaid
sequenceDiagram
    participant A as Member A
    participant S as ASP.NET Core
    participant DB as SQL Server
    participant B as Member B
    A->>S: Likes or comments on a post
    S->>DB: Save interaction and notification
    S-->>B: Push through SignalR
```

## Engineering highlights

- **Real-time updates:** notifications are persisted and pushed to connected users through a SignalR hub.
- **Moderation:** a post is hidden automatically when it reaches five reports.
- **Data modeling:** EF Core relationships for friendships, follows, hashtags and reactions, with unique indexes on likes and favourites.
- **Dynamic interface:** AJAX and partial views update content without full page reloads.
- **Layered solution:** web, application, domain, infrastructure and utility projects.

## Getting started

**You need:** .NET 9 SDK, SQL Server, an SMTP account and OAuth credentials for the sign-in providers.

```bash
git clone https://github.com/mohammedabdelaleem/Wegoo.git
cd Wegoo

# Keep secrets out of source control
dotnet user-secrets set "ConnectionStrings:constr" "Server=.;Database=Wegoo;Trusted_Connection=True;TrustServerCertificate=True;" --project Circle.Web
dotnet user-secrets set "EmailSettings:From" "<sender-email>" --project Circle.Web
dotnet user-secrets set "EmailSettings:Username" "<smtp-username>" --project Circle.Web
dotnet user-secrets set "EmailSettings:Password" "<smtp-app-password>" --project Circle.Web
# SMTP server and port
dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com" --project Circle.Web
dotnet user-secrets set "EmailSettings:Port" "587" --project Circle.Web

# Use the same pattern for Auth:GitHub and Auth:Facebook
dotnet user-secrets set "Auth:Google:ClientId" "<client-id>" --project Circle.Web
dotnet user-secrets set "Auth:Google:ClientSecret" "<client-secret>" --project Circle.Web

dotnet tool install --global dotnet-ef
dotnet ef database update --project Wegoo.Infrastructure --startup-project Circle.Web
dotnet run --project Circle.Web
```

Open `http://localhost:5555` or `https://localhost:5566`.

The migrations include sample members and posts. For external sign-in, register the callback paths `/signin-google`, `/signin-github` and `/signin-facebook` with each provider.

## Roadmap

- Stronger authorization and input validation
- Feed pagination and query optimization
- Automated tests and logging
- Public deployment

## Author

**Mohammed Abdelaleem** · [GitHub](https://github.com/mohammedabdelaleem) · [LinkedIn](https://www.linkedin.com/in/mohammed-abd-el-aleem-b100992a3/) · mohammedabdelaleem20@gmail.com
