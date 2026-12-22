# DevLearn — Learning Management System

A full-stack LMS built to learn **ASP.NET Core (.NET 10)** and **Angular** hands-on.

Users browse courses made of static reading lessons, enroll, mark lessons complete, and
finish a course once every mandatory lesson is done. Admins can create courses and add
lessons from the UI.

> **Note:** Authentication is not implemented yet. Instead, the header has an
> "Acting as" user switcher — pick a user to act as them. Admin-only screens are shown
> when the selected user has the Admin role.

## Features

**Learner**
- Browse all courses, with Enrolled ✓ / Completed ✓ badges on the cards
- Enroll / unenroll from the course page; content is locked until enrolled (and until a user is selected)
- Read lessons in an LMS-style reader with a curriculum sidebar
- Mark a lesson as complete; completed lessons show a ✓ in the sidebar
- Complete the course once all mandatory lessons are done
- **My Courses** page listing your enrollments by status

**Admin** (select an Admin user in the switcher)
- **Create Course** page (`/manage-courses`) — creates a course and opens it
- **Add Lesson** form on the course page — title, reading material, duration, mandatory flag, lesson number

## Tech stack

| Layer    | Technology |
|----------|------------|
| Backend  | ASP.NET Core Web API (.NET 10), EF Core 10, C# records as DTOs |
| Frontend | Angular 21 (standalone components, Signals, new control flow `@if`/`@for`, Reactive Forms) |
| Database | SQL Server 2022 (Docker) |
| API docs | Postman collection included in the repo |

## Project structure

```
LMS/
├── docker-compose.yml          # SQL Server 2022 container
├── Lms.WebApi/                 # Backend (.NET 10 Web API)
│   ├── Controllers/            # Course, CourseContent, User, CourseEnrollment, CourseContentProgress
│   ├── Data/                   # AppDbContext
│   ├── Dtos/                   # Request/response records
│   ├── Models/                 # EF Core entities + enums
│   ├── Migrations/             # EF Core migrations
│   ├── LMS.postman_collection.json
│   └── appsettings.json
└── lms-ui/                     # Frontend (Angular)
    └── src/
        ├── app/
        │   ├── components/     # user-switcher (header), add-lesson-form
        │   ├── pages/          # course-list, course-details, my-courses, manage-courses
        │   ├── services/       # course, user, enrollment, progress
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

### 3. Run the backend

```powershell
dotnet run --launch-profile http
```

API is available at **http://localhost:3000**.

> If `dotnet ef` or a build fails with "file is being used by another process",
> stop the running API (`Ctrl+C`) first — the running exe locks the build output.

### 4. Run the frontend

```powershell
cd lms-ui
npm install   # first time only
npm start
```

UI is available at **http://localhost:4200**.

### 5. Try it

1. Create/select a user: on first run the database is empty — create a user and a
   course via the [Postman collection](#api-testing) (there is no seed data in the repo).
2. In the UI, pick that user from **Acting as** (top right).
3. Open a course → **Enroll** → read a lesson → **Mark as complete**.
4. Finish all mandatory lessons → **Complete course**.
5. As an Admin user: **Create Course** in the header → create a course → **+ Add Lesson**.

## Frontend routes

| Route                  | Page          | Description                                  |
|------------------------|---------------|----------------------------------------------|
| `/courses`             | Course list   | All courses, with enrolled/completed badges  |
| `/courses/:courseId`   | Course reader | Curriculum + reading material, enroll/progress |
| `/my-courses`          | My Courses    | The selected user's enrollments              |
| `/manage-courses`      | Create Course | Admin only — create a course                 |

## API overview

Base URL: `http://localhost:3000`

| Area                  | Endpoints |
|-----------------------|-----------|
| Courses               | `GET /api/Course`, `GET /api/Course/{id}`, `POST /api/Course`, `PUT /api/Course/{id}`, `DELETE /api/Course/{id}` |
| Course contents       | `GET /api/CourseContent/{id}`, `POST /api/CourseContent`, `PUT /api/CourseContent/{id}`, `DELETE /api/CourseContent/{id}` |
| Users                 | `GET /api/User`, `GET /api/User/{id}`, `POST /api/User`, `PUT /api/User/{id}`, `DELETE /api/User/{id}` |
| Enrollments           | `POST /api/CourseEnrollment`, `GET /api/CourseEnrollment/{id}`, `GET /api/CourseEnrollment/user/{userId}`, `GET /api/CourseEnrollment/course/{courseId}`, `POST /api/CourseEnrollment/{id}/complete`, `DELETE /api/CourseEnrollment/{id}` |
| Content progress      | `POST /api/CourseContentProgress`, `GET /api/CourseContentProgress/{id}`, `GET /api/CourseContentProgress?enrollmentId=&courseContentId=`, `GET /api/CourseContentProgress/user/{userId}/course/{courseId}`, `PUT /api/CourseContentProgress/{id}` |

## API testing

Import **`Lms.WebApi/LMS.postman_collection.json`** into Postman. It is organized by
resource (Users, Courses, Course Contents, Enrollments, Course Content Progress,
Cleanup) and uses collection variables (`baseUrl`, `userId`, `courseId`, ...) that are
filled in automatically by its test scripts when you run the requests in order.

## Configuration

| Setting | Where | Purpose |
|---------|-------|---------|
| Database connection string | `Lms.WebApi/appsettings.json` → `ConnectionStrings:DefaultConnection` | SQL Server connection |
| CORS allowed origins | `Lms.WebApi/appsettings.json` → `Cors:AllowedOrigins` | Only the Angular dev server (`http://localhost:4200`) may call the API |
| API base URL | `lms-ui/src/config/index.ts` → `apiUrl` | Frontend → backend address (`http://localhost:3000`) |
| SA password | `docker-compose.yml` + `appsettings.json` | Must match; local development only — move to secrets/environment variables before deploying |

## Data model

- **User** — `Id`, `Name`, `Email` (unique), `Role` (`Learner`/`Admin`), timestamps
- **Course** — `Id`, `Title`, `Description`, timestamps
- **CourseContent** — `Id`, `CourseId`, `Title`, `Content`, `Duration` (minutes),
  `Mandatory`, `SequenceNumber` (unique per course)
- **Enrollment** — `Id`, `UserId`, `CourseId` (unique pair), `IsCompleted`,
  `EnrolledAt`, `CompletedAt`
- **CourseContentProgress** — `Id`, `CourseContentId`, `EnrollmentId` (unique pair),
  `Status` (`NotStarted`/`InProgress`/`Completed`), `CompletedAt`

All primary keys are GUIDs.

## Known limitations / planned next steps

- [ ] Real authentication/authorization (JWT or ASP.NET Core Identity) — replace the
      user switcher, protect admin endpoints with `[Authorize(Roles = "Admin")]`
- [ ] Admin assign/unassign *other* users to courses in the UI (backend endpoints exist)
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
