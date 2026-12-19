// app.routes.ts
import { Routes } from '@angular/router';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { SessionService } from './session.service';

const authGuard = () => {
  const session = inject(SessionService);
  const router = inject(Router);
  return session.currentUser() ? true : router.createUrlTree(['/register']);
};

export const routes: Routes = [
  { path: '', redirectTo: 'events', pathMatch: 'full' },
  {
    path: 'events',
    loadComponent: () => import('./events-page.component').then((m) => m.EventsPageComponent),
  },
  {
    path: 'register',
    loadComponent: () => import('./registration-form.component').then((m) => m.RegistrationFormComponent),
  },
  {
    path: 'attendance',
    canActivate: [authGuard],
    loadComponent: () => import('./attendance-tracker.component').then((m) => m.AttendanceTrackerComponent),
  },
  { path: '**', redirectTo: 'events' },
];
