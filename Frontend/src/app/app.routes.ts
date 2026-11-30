import { Routes } from '@angular/router';

import { MainLayoutComponent } from './layout/main-layout/main-layout.component';
import { authGuard } from './core/guards/auth.guard';

const unavailableFeature = (
  title: string,
  description: string,
  requiredEndpoints: readonly string[],
) => ({
  loadComponent: () =>
    import('./features/feature-unavailable/feature-unavailable.page').then(
      (component) => component.FeatureUnavailablePage,
    ),
  data: { title, description, requiredEndpoints },
});

export const routes: Routes = [
  {
    path: 'login',
    title: 'Sign in | Student Management',
    loadComponent: () => import('./features/login/login.page').then((component) => component.LoginPage),
  },
  {
    path: 'register',
    title: 'Register | Student Management',
    loadComponent: () =>
      import('./features/register/register.page').then((component) => component.RegisterPage),
  },
  {
    path: '',
    component: MainLayoutComponent,
    canActivateChild: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        title: 'Dashboard | Student Management',
        loadComponent: () =>
          import('./features/dashboard/dashboard.page').then(
            (component) => component.DashboardPage,
          ),
      },
      {
        path: 'students',
        title: 'Student Management | Student Management',
        ...unavailableFeature(
          'Student Management',
          'Student records, enrolment, profiles, and academic history will appear here.',
          [
            'Student list and detail endpoints',
            'Course-assignment endpoint',
            'Student status endpoint',
          ],
        ),
      },
      {
        path: 'courses',
        title: 'Course Management | Student Management',
        ...unavailableFeature(
          'Course Management',
          'Create, review, and maintain course information from one workspace.',
          ['Course list and detail endpoints', 'Course create and update endpoints'],
        ),
      },
      {
        path: 'subjects',
        title: 'Subject Management | Student Management',
        ...unavailableFeature(
          'Subject Management',
          'Manage subjects, credit values, semesters, and course assignments.',
          ['Subject list and detail endpoints', 'Subject-to-course assignment endpoint'],
        ),
      },
      {
        path: 'lecturers',
        title: 'Lecturer Management | Student Management',
        ...unavailableFeature(
          'Lecturer Management',
          'Maintain lecturer profiles, availability, and teaching assignments.',
          ['Lecturer list and detail endpoints', 'Lecturer assignment and schedule endpoints'],
        ),
      },
      {
        path: 'lectures',
        title: 'Lecture Management | Student Management',
        ...unavailableFeature(
          'Lecture Management',
          'Plan teaching sessions, timetable slots, groups, and hall allocations.',
          ['Lecture CRUD endpoints', 'Timetable and conflict-detection endpoints'],
        ),
      },
      {
        path: 'attendance',
        title: 'Attendance Management | Student Management',
        ...unavailableFeature(
          'Attendance Management',
          'Mark attendance and review student attendance records and summaries.',
          [
            'Lecture roster endpoint',
            'Attendance read and write endpoints',
            'Attendance summary endpoint',
          ],
        ),
      },
      {
        path: 'examinations',
        title: 'Examination Management | Student Management',
        ...unavailableFeature(
          'Examination Management',
          'Schedule examinations, manage conflicts, and publish examination timetables.',
          ['Examination CRUD endpoints', 'Examination timetable and conflict endpoints'],
        ),
      },
      {
        path: 'lecture-halls',
        title: 'Lecture Hall Management | Student Management',
        ...unavailableFeature(
          'Lecture Hall Management',
          'Manage halls, capacity, availability, and lecture allocations.',
          ['Hall CRUD endpoints', 'Hall availability and allocation endpoints'],
        ),
      },
      {
        path: 'users',
        title: 'User Management | Student Management',
        ...unavailableFeature(
          'User Management',
          'Create accounts, assign roles, and manage account status.',
          ['Authentication contract', 'User and role-management endpoints'],
        ),
      },
      {
        path: 'reports',
        title: 'Reports | Student Management',
        ...unavailableFeature(
          'Reports',
          'Filter, review, and export operational and academic reports.',
          ['Reporting query endpoints', 'Supported export contract'],
        ),
      },
      {
        path: 'notifications',
        title: 'Notifications | Student Management',
        ...unavailableFeature(
          'Notifications',
          'View system and academic notifications for the signed-in user.',
          ['Authentication contract', 'Notification list and read-status endpoints'],
        ),
      },
      {
        path: 'settings',
        title: 'Settings | Student Management',
        ...unavailableFeature(
          'Settings',
          'Personal and application settings will be available after authentication is defined.',
          ['Authentication contract', 'User preferences endpoint'],
        ),
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
