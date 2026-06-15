/* eslint-disable @typescript-eslint/no-unused-vars */
import { Injectable,inject  } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { UserToken, loginModel } from '../model-view/login-model'
import { Observable } from 'rxjs';
import { changepasswordModel } from '../model-view/change_password_model';
import jwtDecode from 'jwt-decode';


@Injectable({
  providedIn: 'root'
})
export class UserLoginService {

  private http = inject(HttpClient);
  private tokenKey = 'userToken'; // مفتاح تخزين التوكن

  private loginUrl = 'https://meryamtest-001-site1.atempurl.com/api/UserAuth/login'
  login(loginInput: loginModel): Observable<any> {
    return this.http.post<any>(this.loginUrl, loginInput);

  }

  
  
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }
  isLoggedIn(): boolean {
    return !!this.getToken();
  }
  
  getLoggedInUser(): UserToken | null {
    const token = this.getToken();
    if (!token) return null;

    try {
      const decoded = jwtDecode<UserToken>(token);
      return decoded;
    } catch {
      return null;
    }
  }
  logout() {
    localStorage.removeItem(this.tokenKey);
  }

}
