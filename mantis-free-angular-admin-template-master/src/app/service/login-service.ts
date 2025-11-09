/* eslint-disable @typescript-eslint/no-unused-vars */
import { Injectable,inject  } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { loginModel } from '../model-view/login-model'
import { Observable } from 'rxjs';
import { changepasswordModel } from '../model-view/change_password_model';


@Injectable({
  providedIn: 'root'
})
export class LoginService {

  private http = inject(HttpClient);

  private loginUrl = 'https://localhost:44343/api/login/login'
  login(loginInput: loginModel): Observable<boolean> {
    return this.http.post<boolean>(this.loginUrl, loginInput);

  }

  
  private sendvercodeUrl = 'https://localhost:44343/api/login/SendVerificationCode'

  sendVerificationCode(vc: changepasswordModel): Observable<boolean> {
    const payload = JSON.parse(JSON.stringify(vc)); // ensures plain object
    return this.http.post<boolean>(this.sendvercodeUrl, payload, {
      headers: { 'Content-Type': 'application/json' }

    });
  }
  private changePasswordUrl = 'https://localhost:44343/api/login/changePassword'

  changePassword(cp: changepasswordModel): Observable<boolean> {
    const payload = JSON.parse(JSON.stringify(cp)); // ensures plain object
    return this.http.post<boolean>(this.changePasswordUrl, payload, {
      headers: { 'Content-Type': 'application/json' }

    });
  }

}
