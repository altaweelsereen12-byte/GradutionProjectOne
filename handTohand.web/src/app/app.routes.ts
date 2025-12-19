import {  Routes } from '@angular/router';
import { HomeComponent } from './pages/home.component/home.component';
import { Shop } from './pages/shop/shop';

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
      },
      ]
  },
  {
    path: '',
    component: Shop, // ← أول صفحة تفتح
    children: [
      
      {
        path: 'shop',
        loadComponent: () =>
          import('./pages/shop/shop').then((c) => c.Shop)
      }
      ]
  },
  // صفحات ثانية
];
