# University Student Management System

A full-stack student-management application with an Angular web client and an ASP.NET Core Web API. It currently provides a protected application shell, API status dashboard, JWT authentication, self-registration, and role-based authorization.

## Technology stack

- **Frontend:** Angular 21, Angular Material, TypeScript, SCSS, RxJS
- **Backend:** ASP.NET Core Web API on .NET 10
- **Authentication:** JWT bearer tokens with `Admin`, `Lecturer`, and `Student` roles
- **Development user storage:** a local JSON file with PBKDF2 password hashes

## Project structure

```text
Student Management System/
├── Frontend/                              # Angular application
│   ├── src/
│   │   ├── app/
│   │   ├── environments/
│   │   ├── main.ts
│   │   └── styles.scss
│   ├── proxy.conf.json                    # Forwards /api to the local backend
│   ├── angular.json
│   └── package.json
├── Backend/                               # .NET layered Web API solution
│   ├── src/
│   │   ├── StudentManagement.API/
│   │   ├── StudentManagement.BLL/
│   │   ├── StudentManagement.DAL/
│   │   └── StudentManagement.Models/
│   ├── tests/
│   │   └── StudentManagement.Tests/
│   └── StudentManagement.slnx
└── README.md
```

## Frontend

The frontend is a standalone Angular application. It uses Angular Router for page navigation, Angular Material for UI components, reactive forms for authentication, and an HTTP interceptor to add JWT bearer tokens to API requests.

### Frontend architecture

```text
Angular application
│
├── core/          API configuration, authentication, route guards, HTTP interceptor
├── layout/        Header, navigation sidebar, and main application shell
├── features/      Routed pages and feature-specific UI
├── environments/  Development and production API URLs
└── app.routes.ts  Top-level route definitions
```

### Frontend file structure

```text
Frontend/src/
├── app/
│   ├── core/
│   │   ├── config/           # API base URL configuration
│   │   ├── guards/           # Authentication route guard
│   │   ├── interceptors/     # JWT authorization header interceptor
│   │   ├── models/           # API and authentication TypeScript models
│   │   └── services/         # Authentication and API-status services
│   ├── features/
│   │   ├── dashboard/        # API connection dashboard
│   │   ├── login/            # Sign-in page
│   │   ├── register/         # Student self-registration page
│   │   └── feature-unavailable/
│   ├── layout/
│   │   ├── header/
│   │   ├── main-layout/
│   │   └── sidebar/
│   ├── app.config.ts         # Angular providers
│   ├── app.routes.ts         # Application routes
│   └── app.ts                # Root component
├── environments/
│   ├── environment.ts
│   └── environment.prod.ts
├── main.ts
└── styles.scss
```

During development, Angular sends `/api` requests through `proxy.conf.json` to `http://localhost:5008`. This avoids browser CORS configuration for local work.

## Backend

The backend uses a layered architecture. Project references flow inward: API → BLL → DAL → Models. The API is responsible for HTTP concerns and JWT tokens; business rules are in BLL; user persistence is in DAL; shared DTOs and role names are in Models.

### Backend architecture

```text
Angular client
    │ HTTP + JWT bearer token
    ▼
StudentManagement.API       Controllers, JWT token issuance, middleware, DI
    ▼
StudentManagement.BLL       Credential validation, registration rules, role assignment
    ▼
StudentManagement.DAL       File-backed development user repository
    ▼
StudentManagement.Models    DTOs, user-account model, shared role constants
```

### Backend file structure

```text
Backend/
├── src/
│   ├── StudentManagement.API/
│   │   ├── Authentication/   # JWT options and token issuer
│   │   ├── Controllers/      # Auth and status HTTP endpoints
│   │   ├── Properties/       # Development launch profile
│   │   ├── Program.cs        # Dependency injection and request pipeline
│   │   └── appsettings*.json
│   ├── StudentManagement.BLL/
│   │   └── Authentication/   # Login and registration business logic
│   ├── StudentManagement.DAL/
│   │   └── Authentication/   # File-backed user-account repository
│   └── StudentManagement.Models/
│       └── Authentication/   # Request/response DTOs and role constants
├── tests/
│   └── StudentManagement.Tests/
│       └── ConfigurationUserAuthenticationServiceTests.cs
└── StudentManagement.slnx
```

## Authentication and roles

| Endpoint | Access | Purpose |
| --- | --- | --- |
| `POST /api/auth/register` | Public | Creates a Student account and returns a JWT |
| `POST /api/auth/login` | Public | Validates credentials and returns a JWT |
| `GET /api/auth/me` | Authenticated | Returns the signed-in user and roles |
| `GET /api/auth/admin` | Admin | Confirms Admin-only authorization |
| `GET /api/status` | Public | Confirms the API is running |

Self-registered users always receive the `Student` role. The browser cannot choose a privileged role.

Development accounts:

| Username | Password | Role |
| --- | --- | --- |
| `admin` | `AdminPassword!42` | Admin |
| `lecturer` | `LecturerPassword!42` | Lecturer |
| `student` | `StudentPassword!42` | Student |

Registered development accounts are written to `Backend/src/StudentManagement.API/App_Data/users.json`. That ignored file contains password hashes, never plaintext passwords. It is a development store, not a production database. Before deploying, use a secure signing key plus a database or identity provider.

## Run the project

### Prerequisites

- .NET SDK 10
- Node.js and npm

### 1. Run the backend

From the repository root:

```powershell
dotnet restore Backend/StudentManagement.slnx
dotnet run --project Backend/src/StudentManagement.API
```

The API runs at `http://localhost:5008`.

### 2. Run the frontend

Open a second terminal from the repository root:

```powershell
cd Frontend
npm install
npm start
```

Open `http://localhost:4200` in your browser. Use **Register** for a new Student account, or sign in with one of the development accounts above.

## Validation commands

```powershell
# From the repository root
dotnet test Backend/StudentManagement.slnx --no-restore

# From the Frontend folder
npm run build
npm test
```

## Production notes

- Set `environment.prod.ts` to the deployed API URL.
- Configure CORS for the deployed frontend origin.
- Replace development JWT values with secure environment or secret-store configuration.
- Replace the file-backed development user store with a database or identity provider.
