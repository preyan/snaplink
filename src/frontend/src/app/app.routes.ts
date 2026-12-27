import { Routes } from '@angular/router';

export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./pages/home/home').then((module) => module.Home)
  },
  {
    path: 'analytics/:code',
    loadComponent: () => import('./pages/analytics/analytics').then((module) => module.Analytics)
  },
  { path: '**', redirectTo: '' }
];
