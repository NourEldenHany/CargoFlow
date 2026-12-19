import { Routes } from '@angular/router';
import { Login } from './features/auth/login/login';
import { guestGuard } from './core/auth/guards/auth.guard';

export const routes: Routes = [
    {path:'', pathMatch:'full' , redirectTo: 'login'},
    // {path:'login', component: Login, canActivate:[guestGuard]}
    {path:'login', component: Login}
];
