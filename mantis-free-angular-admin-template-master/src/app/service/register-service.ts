/* eslint-disable @typescript-eslint/no-explicit-any */
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { RegistrationModel } from '../model-view/registeration-model';// data needed to register a user
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class RegisterService {
  private http = inject(HttpClient); //inject:to use HttpClient-service here

  private registerUrl: string ='https://meryamtest-001-site1.etempurl.com/api/login/register'//api endpoint
  register(input: RegistrationModel): Observable<any> {
    const payload = JSON.parse(JSON.stringify(input)); // ensures plain object
    return this.http.post(this.registerUrl, payload, {
      headers: { 'Content-Type': 'application/json' }
    });
  }

  //function:user input (object matching RegistrationModel
  //post: request from front-end(user)to back-end(server)
}
