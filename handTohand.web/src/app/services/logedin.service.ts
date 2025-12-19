import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import jwtDecode from "jwt-decode";
import { UserToken } from "../model/register-model";

@Injectable({
  providedIn: 'root'
})
export class LogedinService {


  private http = inject(HttpClient);
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن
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
