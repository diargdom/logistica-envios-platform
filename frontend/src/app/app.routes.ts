import type { Routes } from '@angular/router';
import { guestGuard } from './guards/auth.guard';
import { PAGES_ROUTES } from './pages/pages.routes';

export const routes: Routes = [
  {
    path: 'login',
    canActivate: [guestGuard],
    loadComponent: () =>
      import('./pages/login/login.page').then((m) => m.LoginPageComponent),
  },
  ...PAGES_ROUTES,
  {
    path: '**',
    redirectTo: 'envios',
  },
];
