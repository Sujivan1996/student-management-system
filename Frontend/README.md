# University Student Management System Frontend

This is the Angular frontend for the University Student Management System. Phase 1 establishes a strict, standalone Angular application and the folders that later phases will use.

## Verified tools

- Node.js `24.18.1`
- npm `11.6.4`
- Angular CLI `21.2.19`
- Angular Material `21.2.14`

## Architecture

The app uses standalone components, Angular Router, reactive forms (when forms are introduced), Angular Material, SCSS, `HttpClient`, and RxJS. The application is organised by responsibility rather than placing every file in one folder:

```text
src/app/
├── core/                 # Single-instance concerns: API config, auth, guards, interceptors
├── shared/               # Reusable UI components, directives, and pipes
├── layout/               # Header, sidebar, and main application shell
├── features/             # Independently routed business areas
│   ├── dashboard/        # First feature added in Phase 2/3
│   ├── students/
│   ├── courses/
│   ├── subjects/
│   ├── lecturers/
│   ├── lectures/
│   ├── attendance/
│   ├── examinations/
│   ├── lecture-halls/
│   ├── users/
│   ├── reports/
│   └── notifications/
├── app.config.ts         # Application-wide Angular providers
├── app.routes.ts         # Root route table
└── app.ts                # Root standalone component

src/environments/         # Development and production API configuration
```

The empty folders are deliberate placeholders. Each feature will receive its own components, services, models, routes, forms, and utilities when that phase begins.

## API configuration

`src/environments/environment.ts` uses `/api` during development. `proxy.conf.json` forwards that path to the local ASP.NET Core API on `http://localhost:5008`, so browser requests do not require a development CORS policy or a local HTTPS certificate. `API_CONFIG` in `src/app/core/config/api.config.ts` makes that base URL available through Angular dependency injection. The production environment retains the direct HTTPS API URL.

The backend exposes `GET /api/status` plus JWT authentication endpoints: `POST /api/auth/register`, `POST /api/auth/login`, and authenticated `GET /api/auth/me`. New registrations are assigned the Student role and are signed in immediately. The Angular client keeps the short-lived browser session in `sessionStorage`, attaches its JWT through an HTTP interceptor, and redirects unauthenticated visitors to `/login`. The dashboard calls the status route and displays the real connection result. Before a feature service is added, check the backend OpenAPI document and use its actual route, HTTP method, DTO, and role requirements.

Before production deployment, replace the production `apiUrl` with the deployed HTTPS API URL. A browser will also need an explicit CORS policy from the API once the frontend begins making cross-origin requests; that is a backend configuration task and has intentionally not been changed here.

## Run the application

From this folder:

```powershell
npm install
npm start
```

Then visit `http://localhost:4200/`.

If Windows blocks the shared npm cache, use the project-local cache instead:

```powershell
npm install --cache .npm-cache
```

The API can be started separately from the repository root:

```powershell
dotnet run --project ../Backend/src/StudentManagement.API
```

## Validate the frontend

```powershell
npm run build
npm test
```

`npm run build` creates an optimized production bundle. `npm test` uses Angular's Vitest integration and is non-interactive in a normal terminal pipeline.

## What Phase 1 configured

- Angular strict mode and standalone application bootstrapping
- SCSS as the component and global styling language
- Angular Material with a Material 3 Azure theme
- `HttpClient` and asynchronous animations providers
- Development and production environment files
- An initial, accessible setup screen
- Initial feature-based folders ready for the next phases

## Common setup issues

- **`ng` is not recognized:** install Angular CLI globally with `npm install -g @angular/cli`, then reopen the terminal.
- **Port 4200 is busy:** run `npm start -- --port 4201` and open the port shown by Angular.
- **Browser blocks an API request:** confirm the API is running on the configured URL, its development certificate is trusted, and the API allows the Angular origin through CORS.
- **An API route does not work:** do not guess the route or request shape. Check the ASP.NET Core OpenAPI page and the controller/DTO first.

The next intended step is Phase 2: build the responsive shell (header, navigation sidebar, content area, and reusable UI primitives) before adding dashboard data or student-management screens.
