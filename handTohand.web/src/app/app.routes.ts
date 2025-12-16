import {  Routes } from '@angular/router';
import { HomeComponent } from './pages/home.component/home.component';

export const routes: Routes = [
  {
    path: '',
    component: HomeComponent, // ← أول صفحة تفتح
    children: [
      {
        path: '',
        redirectTo: 'home',
        pathMatch: 'full'
      },
      {
        path: 'home',
        loadComponent: () =>
          import('./pages/home.component/home.component').then((c) => c.HomeComponent)
      }]
  },
  // صفحات ثانية
];
