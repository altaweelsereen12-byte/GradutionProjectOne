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

  /*** -------------------------
   * 🔵 الضيوف (Guest)
   * ------------------------- */
  {
    path: '',
    component: GuestLayoutComponent,
    children: [
      {
        path: '',
        redirectTo: 'user-login',
        pathMatch: 'full'
      },
      {
        path: 'user-login',
        loadComponent: () =>
          import('src/app/user/user-login/user-login.component').then(m => m.UserLoginComponent)
      },
      {
        path: 'user-register',
        loadComponent: () =>
          import('src/app/user/user-register/user-register.component').then(m => m.AuthRegisterComponent)
      },
      {
        path: 'forgotpassword',
        loadComponent: () =>
          import('src/app/demo/pages/authentication/forgot-password.component/forgot-password.component').then(c => c.ForgotPasswordComponent)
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
export class AppRoutingModule {}
