import {  Routes } from '@angular/router';
import { HomeComponent } from './pages/home.component/home.component';
import { Shop } from './pages/shop/shop';
import { ProductDetails } from './pages/product-details/product-details';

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
  },{
    path: 'productDetails/:id',
    loadComponent: () =>
      import('./pages/product-details/product-details')
        .then(c => c.ProductDetails)
  },{
    path: 'subproduct/:id',
    loadComponent: () =>
      import('./pages/subproduct/subproduct')
        .then(c => c.Subproduct)
  },{
    path: 'cart',
    loadComponent: () =>
      import('./pages/cart/cart')
        .then(c => c.Cart)
  }
  ,{
    path: 'checkout',
    loadComponent: () =>
      import('./pages/checkout/checkout')
        .then(c => c.Checkout)
  },
  {
    path: 'profile',
    loadComponent: () =>
      import('./pages/user-profile/user-profile')
        .then(c => c.UserProfile)
  },
  
  {
    path: 'shop/:id',
    loadComponent: () =>
      import('./pages/shop/shop').then((c) => c.Shop)
  },
  {
    path: 'service',
    loadComponent: () =>
      import('./pages/services-list/services-list').then((c) => c.ServicesList)
  }, {
    path: 'service/:id',
    loadComponent: () =>
      import('./pages/service-detail/service-detail').then((c) => c.ServiceDetail)
  },
  {
    path: 'search',
    loadComponent: () =>
      import('./pages/search-results/search-results').then((c) => c.SearchResults)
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
 
];
