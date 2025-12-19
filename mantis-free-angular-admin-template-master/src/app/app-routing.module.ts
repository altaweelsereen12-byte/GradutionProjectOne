// angular import
import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';

// Guards
import { AuthGuard } from './guards/auth.guard';
import { UserAuthGuard } from './guards/user-auth.guard';

// Layouts
import { AdminComponent } from './theme/layouts/admin-layout/admin-layout.component';
import { GuestLayoutComponent } from './theme/layouts/guest-layout/guest-layout.component';

export const routes: Routes = [
  {
    path: '',
    component: AdminComponent,
    canActivateChild: [AuthGuard],
    children: [
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      },
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./demo/dashboard/default/default.component').then((c) => c.DefaultComponent)
      },
      {
        path: 'mainproducts',
        loadComponent: () =>
          import('./demo/pages/main-products.component/main-products.component').then(
            (c) => c.MainProductsComponent
          )
      },
      {
        path: 'products',
        loadComponent: () =>
          import('./demo/pages/product.component/product.component').then(
            (c) => c.ProductComponent
          )
      },
      {
        path: 'product/manage',
        loadComponent: () =>
          import('./demo/pages/product.component/manage-product.component/manage-product.component').then(
            (c) => c.ManageProductComponent
          )
      },
      {
        path: 'product/manage/:id',
        loadComponent: () =>
          import('./demo/pages/product.component/manage-product.component/manage-product.component').then(
            (c) => c.ManageProductComponent
          )
      
      },
      {
        path: 'product/view/manage/:id',
        loadComponent: () =>
          import('./demo/pages/product.component/manage-product.component/manage-product.component').then(
            (c) => c.ManageProductComponent
          ),
        data: { isView:true }
      
      },
      {
        path: 'subproducts',
        loadComponent: () =>
          import('./demo/pages/sub-products/sub-products-list.component').then(
            (c) => c.SubProductsListComponent
          )
      },
      {
        path: 'orders',
        loadComponent: () =>
          import('./demo/pages/order.component/order.component').then(
            (c) => c.OrderComponent
          )
      },
      {
        path: 'options',
        loadComponent: () =>
          import('./demo/pages/option.component/option.component').then(
            (c) => c.OptionComponent
          )
      }
    ]
  },

  {
    path: '',
    component: GuestLayoutComponent,
    children: [
      {
        path: 'login',
        loadComponent: () =>
          import('./demo/pages/authentication/auth-login/auth-login.component').then(
            (c) => c.AuthLoginComponent
          )
      },
      {
        path: 'user-login',
        loadComponent: () =>
          import('./demo/pages/authentication/auth-register/auth-register.component').then(
            (c) => c.AuthRegisterComponent
          )
      },
      {
        path: 'forgotpassword',
        loadComponent: () =>
          import('./demo/pages/authentication/forgot-password.component/forgot-password.component').then(
            (c) => c.ForgotPasswordComponent
          )
      }
    ]
  },
       
  /*** -------------------------
   * 🟢 المسؤول (Admin)
   * ------------------------- */
  {
    path: '',
    component: AdminComponent,
    //canActivateChild: [AuthGuard],
    children: [
      {
        path: 'dashboard',
        loadComponent: () =>
          import('./demo/dashboard/default/default.component').then(c => c.DefaultComponent)
      },
     {
  path: 'mainproducts',
  loadComponent: () =>
    import('./demo/pages/main-products.component/main-products.component').then(c => c.MainProductsComponent)
} ,
{
  path: 'admin-list',
  loadComponent: () => import('./demo/pages/admin-list.component/admin-list.component').then(c => c.AdminListComponent)
},
{
  path: 'admin-profile',
  loadComponent: () => import('./demo/pages/admin-profile.component/admin-profile.component').then(c => c.AdminProfileComponent)
}

     
    ]
  },

  /*** -------------------------
   * 🟣 مستخدم بعد تسجيل الدخول
   * ------------------------- */
  {
    path: 'user-dashboard',
    loadComponent: () =>
      import('src/app/demo/dashboard/default/default.component').then(m => m.DefaultComponent),
    canActivate: [UserAuthGuard]
  }

];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
