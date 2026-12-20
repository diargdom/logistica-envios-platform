import type { Routes } from '@angular/router';
import { MainLayoutComponent } from '../components/layout/main-layout/main-layout.component';
import { authGuard } from '../guards/auth.guard';

export const PAGES_ROUTES: Routes = [
  {
    path: '',
    component: MainLayoutComponent,
    canActivate: [authGuard],
    children: [
      {
        path: 'envios',
        loadComponent: () =>
          import('./envios/envios.page').then((m) => m.EnviosPageComponent),
      },
      {
        path: 'reportes',
        loadComponent: () =>
          import('./reportes/reportes.page').then((m) => m.ReportesPageComponent),
      },
      {
        path: '',
        pathMatch: 'full',
        redirectTo: 'envios',
      },
    ],
  },
];
