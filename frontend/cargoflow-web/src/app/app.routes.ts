import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { guestGuard, platformAdminGuard } from './core/auth/guards/auth.guard';
import { PlatformAdminLayout } from './layouts/platform-admin-layout/platform-admin-layout';
import { Dashboard } from './features/platform/dashboard/dashboard';
import { Tenants } from './features/platform/tenants/tenants/tenants';
import { Users } from './features/platform/users/users/users';
import { Health } from './features/platform/health/health/health';
import { AuditLogs } from './features/platform/audit-logs/audit-logs/audit-logs';
import { NotFound } from './features/auth/not-found/not-found';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'login' },
  { path: 'login', component: Login, canActivate: [guestGuard] },
  {
    path: 'platform',
    component: PlatformAdminLayout,
    canActivate: [platformAdminGuard],
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full',
      },
      {
        path: 'dashboard',
        component: Dashboard,
        data: { breadcrumb: 'Dashboard', title: 'Admin Dashboard' },
      },
      {
        path: 'tenants',
        component: Tenants,
        data: { breadcrumb: 'Tenant Management' },
      },
      {
        path: 'users',
        component: Users,
        data: { breadcrumb: 'Users Management' },
      },
      {
        path: 'health',
        component: Health,
        data: { breadcrumb: 'Health' },
      },
      {
        path: 'audit-logs',
        component: AuditLogs,
        data: { breadcrumb: 'Audit Logs' },
      },
    ],
  },
  {
    path: 'not-found',
    component: NotFound,
  },
  {
    path: '**',
    redirectTo: 'not-found',
  },
];
