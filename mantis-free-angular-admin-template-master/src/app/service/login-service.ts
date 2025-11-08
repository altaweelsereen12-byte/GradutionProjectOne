/* eslint-disable @typescript-eslint/no-unused-vars */
import { Injectable,inject  } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { loginModel } from '../model-view/login-model'
import { Observable } from 'rxjs';


@Injectable({
  providedIn: 'root'
})
export class LoginService {

  private http = inject(HttpClient);

  private loginUrl = 'https://localhost:44343/api/login/login'
  login(loginInput: loginModel): Observable<boolean> {
    return this.http.post<boolean>(this.loginUrl, loginInput);


  }
}
