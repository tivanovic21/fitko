# Fitko Fitness Challenge

Fitko is a small full-stack fitness challenge application. It lets users register, log fitness activities, earn points, view a personal dashboard, and compare rankings on a global leaderboard.

## Architecture

The backend is intentionally simple and uses two projects:

- `Fitko.API` contains ASP.NET Core controllers, DTOs, request/response messaging models, validation, scoring, and HTTP response mapping.
- `Fitko.Data` contains EF Core entities, `FitkoDbContext`, entity configuration, migrations, and persistence-focused DbContext extension methods.

There is no repository layer and no separate service project. For this assignment controllers orchestrate the use case flow directly:

```text
Angular UI -> API DTO -> API request/validation/business logic -> Data extension methods -> SQLite
```

The frontend is an Angular app in `Fitko.Web`. It is intentionally separate from the backend and talks to the API over HTTP.

## Implemented Features

- Name-based registration and login simulation.
- Login and registration actions available from the public leaderboard header.
- Public leaderboard as the application entry screen.
- Frontend route protection for the personal dashboard using a `userId` cookie.
- SQLite database stored as a standalone file, not in memory.
- EF Core migrations for database setup and demo data.
- Activity logging for:
  - running, walking, cycling with distance in km
  - gym, swimming with duration in `minutes:seconds`
  - daily steps without a sport
- Points calculation:
  - running: `floor(km * 100)`
  - walking: `floor(km * 50)`
  - cycling: `floor(km * 25)`
  - swimming: `full minutes * 15`
  - gym: `full minutes * 5`
  - daily steps: `floor(steps / 100)`
- Personal dashboard with total points, activity count, top sport, personal best, computed streak, recent activities, volume chart, and preferred sport breakdown.
- Global leaderboard with all-time and last-7-days filters, ranking trends, and seeded demo users.

## Demo Users

Useful accounts to try:

| First name | Last name |
| --- | --- |
| Marko | Markić |
| Ana | Sprint | 
| Ivan | Cycle | 
| Lena | Marathon |
| Toni | Test | 
| Sara | Swim | 
| Noah | Steps |

You can also register a new user from the frontend. Duplicate first-name/last-name combinations are rejected case-insensitively in application logic.

Login is simulated by entering an existing user's first and last name.

## Backend Setup

Requirements:

- .NET 8 SDK

From the repository root:

```bash
dotnet restore
dotnet build Fitko.sln
dotnet ef database update --project Fitko.Data/Fitko.Data.csproj --startup-project Fitko.Data/Fitko.Data.csproj
dotnet run --project Fitko.API/Fitko.API.csproj --launch-profile http
```

The API usually runs at:

```text
http://localhost:5118
```

Swagger is available at:

```text
http://localhost:5118/swagger
```

The SQLite database file is:

```text
fitko.db
```

## Frontend Setup

Requirements:

- Node 22
- npm

From the repository root:

```bash
cd Fitko.Web
npm install
npm start
```

The Angular app runs at:

```text
http://localhost:4200
```

The root page opens the public leaderboard. Use the Login or Register actions in the header to open a compact form and access a personal dashboard.

If you use `nvm`, the frontend includes an `.nvmrc`:

```bash
cd Fitko.Web
nvm use
npm start
```

## Main API Endpoints

```text
POST /api/auth/register
POST /api/auth/login
GET  /api/activity-types
POST /api/activities
GET  /api/leaderboard
GET  /api/leaderboard?period=last7days
GET  /api/users/{userId}/activities
GET  /api/users/{userId}/dashboard
```

## Notes

- Authentication is intentionally simulated on the frontend and isn't checked on the backend because it wasn't a requested feature. The global leaderboard is public; the personal dashboard is guarded on the frontend.
- Demo data is seeded through EF migrations so the leaderboard and dashboard have enough data to evaluate the UI.
- The project keeps business rules in the API layer and persistence details in the Data layer.
- The project's architecture is intentionally minimal because for the scope of the project, implementing N-layer or Clean Architecture would be an overengineered approach. 
