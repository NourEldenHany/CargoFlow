import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { guestGuard } from './core/auth/guards/auth.guard';
import { PlatformAdminLayout } from './layouts/platform-admin-layout/platform-admin-layout';
import { Dashboard } from './features/platform/dashboard/dashboard';
import { Tenants } from './features/platform/tenants/tenants/tenants';
import { Users } from './features/platform/users/users/users';
import { Health } from './features/platform/health/health/health';
import { AuditLogs } from './features/platform/audit-logs/audit-logs/audit-logs';

export const routes: Routes = [
    {path:'', pathMatch:'full' , redirectTo: 'login'},
    // {path:'login', component: Login, canActivate:[guestGuard]}
    {path:'login', component: Login},
    {
    path: 'platform',
    component: PlatformAdminLayout,
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        component: Dashboard,
        data: { breadcrumb: 'Dashboard', title: 'Admin Dashboard' }
      },
      {
         path: 'tenants',
         component: Tenants,
         data: { breadcrumb: 'Tenant Management' }
       },
       {
         path: 'users',
         component: Users,
         data: { breadcrumb: 'Users Management' }
       },
       {
         path: 'health',
         component: Health,
         data: { breadcrumb: 'Health' }
       },
       {
         path: 'audit-logs',
         component: AuditLogs,
         data: { breadcrumb: 'Audit Logs' }
       }
    ]
  }
];
