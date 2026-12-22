# DevLearn — Learning Management System

A full-stack LMS built to learn **ASP.NET Core (.NET 10)** and **Angular** hands-on.

Users browse courses made of static reading lessons, enroll, mark lessons complete, and
finish a course once every mandatory lesson is done. Admins can create courses and add
lessons from the UI.

Users log in with email and password; the API issues a JWT and always reads the caller's
identity from it. Admin-only screens are shown when the logged-in user has the Admin role.

## Features

**Learner**
- Browse all courses, with Enrolled ✓ / Completed ✓ badges on the cards
- Enroll / unenroll from the course page; content is locked until enrolled
- Read lessons in an LMS-style reader with a curriculum sidebar
- Mark a lesson as complete; completed lessons show a ✓ in the sidebar
- Complete the course once all mandatory lessons are done
- **My Courses** page listing your enrollments by status

**Admin** (log in with an Admin account)
- **Create Course** page (`/manage-courses`) — creates a course and opens it
- **Add Lesson** form on the course page — title, reading material, duration, mandatory flag, lesson number

## Tech stack

| Layer    | Technology |
|----------|------------|
| Backend  | ASP.NET Core Web API (.NET 10), EF Core 10, C# records as DTOs |
| Auth     | JWT bearer tokens, ASP.NET Core `PasswordHasher` |
| Frontend | Angular 21 (standalone components, Signals, new control flow `@if`/`@for`, Reactive Forms) |
| Database | SQL Server 2022 (Docker) |
| API docs | Postman collection included in the repo |

## Project structure

```
LMS/
├── docker-compose.yml          # SQL Server 2022 container
├── Lms.WebApi/                 # Backend (.NET 10 Web API)
│   ├── Controllers/            # Auth, Course, CourseContent, User, CourseEnrollment, CourseContentProgress
│   ├── Data/                   # AppDbContext
│   ├── Dtos/                   # Request/response records
│   ├── Extensions/             # ClaimsPrincipal.GetUserId()
│   ├── Services/               # TokenService (creates JWTs)
│   ├── Models/                 # EF Core entities + enums
│   ├── Migrations/             # EF Core migrations
│   ├── LMS.postman_collection.json
│   └── appsettings.json
└── lms-ui/                     # Frontend (Angular)
    └── src/
        ├── app/
        │   ├── auth/           # HTTP interceptor, route guards
        │   ├── components/     # header, add-lesson-form
        │   ├── pages/          # login, course-list, course-details, my-courses, manage-courses
        │   ├── services/       # auth, course, enrollment, progress
        │   └── models/         # TypeScript interfaces/enums mirroring the C# DTOs
        └── config/index.ts     # apiUrl = http://localhost:3000
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Node.js](https://nodejs.org/) (LTS) with npm
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) running
- EF Core CLI tool (for applying migrations):
  ```powershell
  dotnet tool install --global dotnet-ef --version 10.0.0
  ```

## Run locally

### 1. Start the database

```powershell
docker compose up -d
```

This starts SQL Server 2022 on port `1433` (database `LmsDb`, user `sa`).
The password in `docker-compose.yml` must match `ConnectionStrings:DefaultConnection`
in `Lms.WebApi/appsettings.json` (both are `Admin@123` locally).

### 2. Apply migrations

```powershell
cd Lms.WebApi
dotnet ef database update
```

### 3. Set the JWT signing key (first time only)

The key is kept in user-secrets, not in the repo. Use any random string of 32+ characters:

```powershell
dotnet user-secrets set "Jwt:Key" "<random string, at least 32 characters>"
```

### 4. Run the backend

```powershell
dotnet run --launch-profile http
```

API is available at **http://localhost:3000**.

> If `dotnet ef` or a build fails with "file is being used by another process",
> stop the running API (`Ctrl+C`) first — the running exe locks the build output.

### 5. Run the frontend

```powershell
cd lms-ui
npm install   # first time only
npm start
```

UI is available at **http://localhost:4200**.

### 6. Try it

1. On first run the database is empty (there is no seed data in the repo). Create an account
   with `POST /api/Auth/register` from the [Postman collection](#api-testing). New accounts are
   always Learners; to get the first Admin, run
   `UPDATE Users SET Role = 1 WHERE Email = '<email>'` in the database.
2. Log in at http://localhost:4200.
3. Open a course → **Enroll** → read a lesson → **Mark as complete**.
4. Finish all mandatory lessons → **Complete course**.
5. As an Admin: **Create Course** in the header → create a course → **+ Add Lesson**.

## Frontend routes

| Route                  | Page          | Description                                  |
|------------------------|---------------|----------------------------------------------|
| `/login`               | Login         | Email and password; every other page requires it |
| `/courses`             | Course list   | All courses, with enrolled/completed badges  |
| `/courses/:courseId`   | Course reader | Curriculum + reading material, enroll/progress |
| `/my-courses`          | My Courses    | The logged-in user's enrollments             |
| `/manage-courses`      | Create Course | Admin only — create a course                 |

## API overview

Base URL: `http://localhost:3000`

| Area                  | Endpoints |
|-----------------------|-----------|
| Auth                  | `POST /api/Auth/register`, `POST /api/Auth/login` (public), `GET /api/Auth/me` |
| Courses               | `GET /api/Course`, `GET /api/Course/{id}`, `POST /api/Course`, `PUT /api/Course/{id}`, `DELETE /api/Course/{id}` |
| Course contents       | `GET /api/CourseContent/{id}`, `POST /api/CourseContent`, `PUT /api/CourseContent/{id}`, `DELETE /api/CourseContent/{id}` |
| Users (admin)         | `GET /api/User`, `GET /api/User/{id}`, `PUT /api/User/{id}`, `DELETE /api/User/{id}` |
| Enrollments           | `POST /api/CourseEnrollment`, `GET /api/CourseEnrollment/{id}`, `GET /api/CourseEnrollment/me`, `GET /api/CourseEnrollment/course/{courseId}` (admin), `POST /api/CourseEnrollment/{id}/complete`, `DELETE /api/CourseEnrollment/{id}` |
| Content progress      | `POST /api/CourseContentProgress`, `GET /api/CourseContentProgress/{id}`, `GET /api/CourseContentProgress?enrollmentId=&courseContentId=`, `GET /api/CourseContentProgress/me/course/{courseId}`, `PUT /api/CourseContentProgress/{id}` |

## API testing

Import **`Lms.WebApi/LMS.postman_collection.json`** into Postman. It is organized by
resource (Auth, Users, Courses, Course Contents, Enrollments, Course Content Progress,
Cleanup) and uses collection variables (`baseUrl`, `userId`, `courseId`, ...) that are
filled in automatically by its test scripts when you run the requests in order.

## Configuration

| Setting | Where | Purpose |
|---------|-------|---------|
| Database connection string | `Lms.WebApi/appsettings.json` → `ConnectionStrings:DefaultConnection` | SQL Server connection |
| JWT signing key | user-secrets → `Jwt:Key` | Signs and validates tokens; keep it private |
| JWT issuer, audience, expiry | `Lms.WebApi/appsettings.json` → `Jwt` | Token settings |
| CORS allowed origins | `Lms.WebApi/appsettings.json` → `Cors:AllowedOrigins` | Only the Angular dev server (`http://localhost:4200`) may call the API |
| API base URL | `lms-ui/src/config/index.ts` → `apiUrl` | Frontend → backend address (`http://localhost:3000`) |
| SA password | `docker-compose.yml` + `appsettings.json` | Must match; local development only — move to secrets/environment variables before deploying |

## Data model

- **User** — `Id`, `Name`, `Email` (unique), `Role` (`Learner`/`Admin`), `PasswordHash`, timestamps
- **Course** — `Id`, `Title`, `Description`, timestamps
- **CourseContent** — `Id`, `CourseId`, `Title`, `Content`, `Duration` (minutes),
  `Mandatory`, `SequenceNumber` (unique per course)
- **Enrollment** — `Id`, `UserId`, `CourseId` (unique pair), `IsCompleted`,
  `EnrolledAt`, `CompletedAt`
- **CourseContentProgress** — `Id`, `CourseContentId`, `EnrollmentId` (unique pair),
  `Status` (`NotStarted`/`InProgress`/`Completed`), `CompletedAt`

All primary keys are GUIDs.

## Known limitations / planned next steps

- [ ] Restrict creating, editing and deleting courses/lessons to Admins in the API (only the UI hides it today)
- [ ] Return lesson content only to enrolled users, and check mandatory lessons when completing a course
- [ ] Register page in the UI
- [ ] Admin assign/unassign *other* users to courses
- [ ] Input validation and global error handling on the API
- [ ] Pagination and search on list endpoints
- [ ] Move secrets (DB password, connection string) out of `appsettings.json`
- [ ] Rich content beyond plain-text lessons (images, video, markdown)

## Scripts

Backend (`Lms.WebApi`):

```powershell
dotnet run --launch-profile http   # run API on http://localhost:3000
dotnet build                       # build
dotnet ef migrations add <Name>    # add a migration
dotnet ef database update          # apply migrations
```

Frontend (`lms-ui`):

```powershell
npm start                          # dev server on http://localhost:4200
npm run build                      # production build into dist/
npm test                           # unit tests
```

## Deploy to Azure (App Service + Azure SQL)

In production, a **single Linux App Service** serves both the .NET API and the compiled Angular static files from `wwwroot/`.

### 1. Build, bundle, and zip

```powershell
# From the repo root:
cd lms-ui
npx ng build
cd ..

# Copy compiled Angular files into the .NET API's wwwroot/
Remove-Item -Recurse -Force Lms.WebApi\wwwroot -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force Lms.WebApi\wwwroot | Out-Null
Copy-Item -Recurse lms-ui\dist\lms-ui\browser\* Lms.WebApi\wwwroot\

# Publish the .NET API (includes wwwroot/)
dotnet publish Lms.WebApi\Lms.WebApi.csproj -c Release -o publish

# Zip with tar.exe (uses Linux-safe '/' paths; PowerShell Compress-Archive uses '\' which fails on Linux App Service)
Remove-Item publish.zip -Force -ErrorAction SilentlyContinue
Push-Location publish
tar.exe -a -c -f ..\publish.zip *
Pop-Location
```

### 2. Deploy to Azure App Service

```powershell
# Optional: keep a separate personal Azure CLI profile
$env:AZURE_CONFIG_DIR = "$HOME\.azure-personal"
az login

az webapp deploy --resource-group DevLearn --name devlearn --src-path publish.zip --type zip
```

### 3. Apply EF Core migrations to Azure SQL

Ensure your current IP is allowed under **SQL Server → Networking** in the Azure Portal, then:

```powershell
cd Lms.WebApi
$cs = Read-Host "Paste Azure SQL connection string"
dotnet ef database update --connection $cs
```

### 4. App Service configuration

Under **App Service → Settings → Environment variables → App settings**, set:
- `ConnectionStrings__DefaultConnection` = your Azure SQL ADO.NET connection string.
- `Jwt__Key` = a random string of 32+ characters (use a different one from your local key).
