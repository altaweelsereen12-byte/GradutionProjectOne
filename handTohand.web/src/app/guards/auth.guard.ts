import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { LogedinService } from '../services/logedin.service';

export const AuthGuard: CanActivateFn = () => {
  const router = inject(Router);
  const logedinService = inject(LogedinService);


  if (!logedinService.isLoggedIn()) {
    router.navigate(['/home']);
    return false;
  }
  return true;
};
