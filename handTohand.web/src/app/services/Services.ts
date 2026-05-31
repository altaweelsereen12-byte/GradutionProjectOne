// services.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import jwtDecode from 'jwt-decode';
import { UserToken } from '../model/register-model';

export class ServiceOffering {
  id: number;
  title: string;
  description: string;
  category: string;
  price: number;
  imageUrl: string | null;
  isAvailable: boolean;
  providerName: string;
  providerId: number;
  createdAt: string;
}

export class CreateServiceDto {
  title: string;
  description: string;
  category: string;
  price: number;
  imageUrl?: string;
}

export class AddToCartDto {
  serviceOfferingId: number;
  notes?: string;
}

// src/app/model/service-comment.model.ts

export interface ServiceReplyDto {
  id: number;
  userId: string;
  userName: string;
  content: string;
  createdAt: string;
}

export interface ServiceCommentDto {
  id: number;
  userId: string;
  userName: string;
  content: string;
  createdAt: string;
  likesCount: number;
  dislikesCount: number;
  userReaction: boolean | null;  // true=liked, false=disliked, null=none
  replies: ServiceReplyDto[];
  // UI state (not from server)
  showReplies?: boolean;
}

export interface ServiceRatingStatsDto {
  averageStars: number;
  totalRatings: number;
  userStars: number;
}
@Injectable({ providedIn: 'root' })
export class ServicesService {

  constructor() { }

  private http = inject(HttpClient);


  private api = 'https://localhost:44343/api/services'; 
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


  getAll(): Observable<ServiceOffering[]> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<ServiceOffering[]>(this.api, { headers: headers });
  }

  getById(id: number): Observable<ServiceOffering> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<ServiceOffering>(`${this.api}/${id}`, { headers: headers });
  }

  getMyServices(): Observable<ServiceOffering[]> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<ServiceOffering[]>(`${this.api}/my`, { headers: headers });
  }

  create(dto: CreateServiceDto): Observable<any> {
    const token = this.getToken();

   
    return this.http.post(this.api, dto , {
      headers: {
        Authorization: `Bearer ${token}`
      }
    });
  }

  delete(id: number): Observable<any> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    return this.http.delete(`${this.api}/${id}`, { headers: headers });
  }

  addToCart(dto: AddToCartDto): Observable<any> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    return this.http.post(`${this.api}/add-to-cart`, dto, { headers: headers } );
  }
}
