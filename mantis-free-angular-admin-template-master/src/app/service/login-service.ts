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
export class LoginService {

  private http = inject(HttpClient);
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن

  private loginUrl = 'https://meryamtest-001-site1.atempurl.com/api/Login/login'
  login(loginInput: loginModel): Observable<any> {
    const payload = JSON.parse(JSON.stringify(loginInput)); // ensures plain object

    return this.http.post<any>(this.loginUrl, payload, {
      headers: { 'Content-Type': 'application/json' }

    });
  }

  
  private sendvercodeUrl = 'https://meryamtest-001-site1.atempurl.com/api/login/SendVerificationCode'

  sendVerificationCode(vc: changepasswordModel): Observable<any> {
    const payload = JSON.parse(JSON.stringify(vc)); // ensures plain object
    return this.http.post<any>(this.sendvercodeUrl, payload, {
      headers: { 'Content-Type': 'application/json' }

    });
  }
  private changePasswordUrl = 'https://meryamtest-001-site1.atempurl.com/api/login/changePassword'

  changePassword(cp: changepasswordModel): Observable<any> {
    const payload = JSON.parse(JSON.stringify(cp)); // ensures plain object
    return this.http.post<any>(this.changePasswordUrl, payload, {
      headers: { 'Content-Type': 'application/json' }

    });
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
