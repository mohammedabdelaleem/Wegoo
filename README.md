# Wegoo — Social Networking Application

Wegoo is a social networking web application built with ASP.NET Core MVC. Members can share posts and image stories, interact with other users, manage friend and follow relationships, and receive notifications. The solution separates the web UI, application contracts, domain models, infrastructure, and shared utilities into five .NET projects.

> **Project status:** This README describes features visible in the repository source. No verified live demo, deployment workflow, automated test project, or screenshots of the running application were found. Configure your own SQL Server, email, and OAuth provider credentials for local use.

## Features

### Member experience

- Register, sign in, confirm an email address, and request a password reset using ASP.NET Core Identity.
- Sign in with configured Google, GitHub, or Facebook OAuth providers.
- Browse a feed of public posts and posts visible to the signed-in user; create, edit, and manage your own posts.
- Create image-based stories. The feed and story retrieval queries show stories created within the previous 24 hours.
- Like and favorite posts, comment on posts, and view comments.
- Send and manage friend requests, view friends and suggested users, and follow/unfollow users.
- Receive notifications for social activity. Notifications are persisted in SQL Server and sent to connected users through SignalR.
- Hide posts from your own feed; post owners can delete their own posts.

### Administration

The `/Admin` area includes role-protected dashboard, post, report, role, and user controllers. The admin dashboard requires the `Admin` role. Do not assume a default administrator account or password; inspect and configure local seed data deliberately.

## Architecture and technology

| Project | Responsibility |
| --- | --- |
| `Circle.Web` (`Wegoo.Web.csproj`) | ASP.NET Core MVC app, Razor views, controllers, admin area, view models, authentication setup, and SignalR hub endpoint |
| `Wegoo.Application` | Application interfaces and contracts |
| `Wegoo.Domain` | Entities and DTOs for posts, stories, comments, likes, friendships, follows, and notifications |
| `Wegoo.Infrastructure` | EF Core `AppDbContext`, SQL Server configuration, repositories, services, migrations, and notification hub |
| `Wegoo.Utilities` | Shared constants, role/status values, and helper extensions |

**Verified stack:** C#, .NET 9, ASP.NET Core MVC, Entity Framework Core 9, SQL Server, ASP.NET Core Identity, SignalR, Mapster, Razor, HTML, CSS, Bootstrap, and JavaScript. OAuth integrations use the Google, GitHub, and Facebook authentication packages.

The application maps its SignalR hub at `/notificationHub`. A draw.io file is included at [`Wegoo.drawio`](https://github.com/mohammedabdelaleem/Wegoo/blob/main/Wegoo.drawio).

## Repository layout

```text
Wegoo.sln
Circle.Web/                 MVC web app (project file: Wegoo.Web.csproj)
  Areas/Admin/              Role-protected administration
  Controllers/              Feed, posts, stories, friendships, and account flows
  Views/                    Razor pages and partials
  ViewModels/               MVC view models
  wwwroot/                  CSS, JavaScript, and uploaded files
Wegoo.Application/          Application interfaces
Wegoo.Domain/               Domain entities and DTOs
Wegoo.Infrastructure/       EF Core, repositories, services, hubs, migrations
Wegoo.Utilities/            Shared constants and extensions
Wegoo.drawio                Draw.io diagram source
```

## Prerequisites

- .NET 9 SDK
- SQL Server (local SQL Server, LocalDB, or another SQL Server instance)
- EF Core CLI (`dotnet-ef`) for applying migrations
- SMTP account to test email confirmation and password reset
- OAuth applications for any external login providers you want to test (Google, GitHub, Facebook)

Install the EF Core CLI if needed:

```bash
dotnet tool install --global dotnet-ef --version 9.0.16
```

## Configuration

`Circle.Web/appsettings.json` contains a local SQL Server connection string and blank email/OAuth credentials. The web project defines a User Secrets ID; keep real credentials out of source control and configure them locally with User Secrets.

```bash
dotnet user-secrets set "ConnectionStrings:constr" "Server=.;Database=Wegoo;Trusted_Connection=True;TrustServerCertificate=True;" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "EmailSettings:From" "<sender-email>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "EmailSettings:SmtpServer" "smtp.gmail.com" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "EmailSettings:Port" "587" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "EmailSettings:Username" "<smtp-username>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "EmailSettings:Password" "<smtp-password-or-app-password>" --project Circle.Web/Wegoo.Web.csproj
```

For external sign-in, set the provider keys for each provider you enable:

```bash
dotnet user-secrets set "Auth:Google:ClientId" "<google-client-id>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "Auth:Google:ClientSecret" "<google-client-secret>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "Auth:GitHub:ClientId" "<github-client-id>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "Auth:GitHub:ClientSecret" "<github-client-secret>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "Auth:Facebook:ClientId" "<facebook-app-id>" --project Circle.Web/Wegoo.Web.csproj
dotnet user-secrets set "Auth:Facebook:ClientSecret" "<facebook-app-secret>" --project Circle.Web/Wegoo.Web.csproj
```

Register matching HTTPS callback URLs with each OAuth provider. The configured callback paths are `/signin-google`, `/signin-github`, and `/signin-facebook`. For hosted environments, use the hosting platform's secret store. Environment variables can use double underscores in place of colons, for example `ConnectionStrings__constr` and `Auth__Google__ClientId`.

The checked-in settings also contain blank `StripeKeys` values, but the inspected project files do not show a Stripe checkout workflow. Payment is not documented as an implemented feature here; confirm whether those settings are still needed before configuring them.

## Database and migrations

EF Core migrations are in `Wegoo.Infrastructure/Migrations`. From the solution root, apply them to the SQL Server database configured above:

```bash
dotnet ef database update --project Wegoo.Infrastructure/Wegoo.Infrastructure.csproj --startup-project Circle.Web/Wegoo.Web.csproj
```

To add a migration after changing the model:

```bash
dotnet ef migrations add <MigrationName> --project Wegoo.Infrastructure/Wegoo.Infrastructure.csproj --startup-project Circle.Web/Wegoo.Web.csproj
```

Review the entity configuration and seed data before applying migrations to a shared database.

## Run locally

From the repository root, after configuring SQL Server and applying migrations:

```bash
dotnet restore Wegoo.sln
dotnet run --project Circle.Web/Wegoo.Web.csproj
```

The checked-in Development launch settings use:

- `http://localhost:5555`
- `https://localhost:5566`

Open the URL printed by `dotnet run`. Email confirmation requires working SMTP configuration. External sign-in requires the corresponding provider credentials and registered callback URLs.

## Screenshots

The repository includes application assets, but no verified screenshots of the running application. Add screenshots captured from a local run here:

```text
<!-- Replace these placeholders with screenshots captured from the running application. -->
![Wegoo social feed](docs/images/social-feed.png)
![Post and comments](docs/images/post-comments.png)
![Friends and notifications](docs/images/friends-notifications.png)
![Admin dashboard](docs/images/admin-dashboard.png)
```

## API and documentation

The application primarily uses MVC controllers, Razor views, and JSON/partial-view responses for interactive page actions. No Swagger/OpenAPI configuration or standalone API reference was found in the project files. The SignalR notification hub is mapped at `/notificationHub`.

## Testing

No test project or automated test instructions were found in the repository. Build the solution locally with:

```bash
dotnet build Wegoo.sln
```

## Deployment and demo

No deployment manifests, CI/CD workflow, or verified live demo URL were found. Add a demo link only after confirming a deployment is accessible and its database, SMTP, and OAuth settings are configured.

## Security and known limitations

- Keep database, SMTP, and OAuth secrets out of source control. Use User Secrets for local development and a secret store in hosted environments.
- The registration action accepts a role value from the submitted registration model and uses it when assigning a role. Restrict and validate role assignment on the server before exposing public registration; the admin area itself checks for the `Admin` role.
- Story queries filter to items created during the last 24 hours, but the source contains a TODO for deleting expired story records. Do not assume old story files or rows are automatically cleaned up.
- User uploads are stored below `Circle.Web/wwwroot/Uploads`; choose persistent storage if uploaded files must survive redeployments.
- Stripe configuration keys are present, but no checkout or payment flow was verified in the inspected source.
- This README documents inspected source behavior and does not claim that the app has had a production security review.

## Author

**Mohammed Abdelaleem** — [GitHub profile](https://github.com/mohammedabdelaleem)

Add a verified LinkedIn profile URL here if you want recruiters to contact you there.
