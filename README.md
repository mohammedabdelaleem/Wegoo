# Wegoo – Social Media Platform

A social networking web application built with **ASP.NET Core 9 MVC**, **Entity Framework Core**, **SQL Server** and **SignalR**. Members share posts and stories, build connections and receive live notifications, while administrators moderate reported content.

![.NET](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927)
![SignalR](https://img.shields.io/badge/Real--time-SignalR-0A7BBB)

<!-- SCREENSHOTS -->

## Features

**Members**
- Posts with images, hashtags, editing, deletion and visibility control
- Image stories shown for 24 hours
- Likes, comments and favourites
- Friend requests, follows and friend suggestions
- Stored and live notifications
- Email confirmation, password reset and Google, GitHub or Facebook sign-in

**Administrators**
- Dashboard, user and role management
- Review reported posts, then remove them or dismiss the reports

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
# Repeat for GitHub and Facebook
dotnet user-secrets set "Auth:Google:ClientId" "<client-id>" --project Circle.Web
dotnet user-secrets set "Auth:Google:ClientSecret" "<client-secret>" --project Circle.Web

dotnet tool install --global dotnet-ef
dotnet ef database update --project Wegoo.Infrastructure --startup-project Circle.Web
dotnet run --project Circle.Web
```

Open `http://localhost:5555`.

## Roadmap

- Stronger authorization and input validation
- Feed pagination and query optimization
- Automated tests and logging
- Public deployment

## Author

**Mohammed Abdelaleem** · [GitHub](https://github.com/mohammedabdelaleem) · [LinkedIn](https://www.linkedin.com/in/mohammed-abd-el-aleem-b100992a3/) · mohammedabdelaleem20@gmail.com
