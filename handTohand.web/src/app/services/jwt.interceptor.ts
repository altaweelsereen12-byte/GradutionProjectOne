import { Injectable } from '@angular/core';
import {
  HttpRequest,
  HttpHandlerFn,
  HttpInterceptorFn
} from '@angular/common/http';
import { inject } from '@angular/core';
import { LogedinService } from './logedin.service';

// ✅ طريقة Angular 16+ الجديدة: Interceptor كـ function مش class
export const JwtInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(LogedinService);
  const token = authService.getToken();

  if (token) {
    const cloned = req.clone({
      setHeaders: { Authorization: `Bearer ${token}` }
    });
    return next(cloned);
  }

  return next(req);
};
