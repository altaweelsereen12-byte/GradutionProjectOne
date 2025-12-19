import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { UserLoginService } from '../service/user-login-service';// خدمة تسجيل دخول المستخدم

export const UserAuthGuard: CanActivateFn = () => {
  const loginService = inject(UserLoginService);
  const router = inject(Router);
  // تحقق إذا هناك توكن موجود يعني المستخدم مسجل دخول

  if (!loginService.isLoggedIn()) {
        // إعادة توجيه إلى صفحة تسجيل دخول المستخدم

    router.navigate(['/user-login']);
    return false;
  }
  return true; // المستخدم مسجل دخول، يسمح بالدخول للـ route
};
