// =============================================
// 📁 src/app/features/comments/comment.models.ts
// =============================================



// =============================================
// 📁 src/app/features/comments/comment.service.ts
// =============================================
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CommentDto, RatingStats } from '../model/productHub-model';
import jwtDecode from 'jwt-decode';
import { UserToken } from '../model/register-model';

@Injectable({ providedIn: 'root' })
export class CommentService {
  private http = inject(HttpClient);
  private base = 'https://meryamtest-001-site1.etempurl.com/api';   // غيّر للـ URL الحقيقي إذا لزم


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

  // ── تعليقات ───────────────────────────────
  getComments(productId: number): Observable<CommentDto[]> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<CommentDto[]>(`${this.base}/comments/product/${productId}`, {
      headers: headers});
  }

  addComment(productId: number, content: string): Observable<number> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    const body = {
      productId,
      content
    };

    return this.http.post<number>(`${this.base}/comments`, body, { headers });
  }

  updateComment(id: number, content: string): Observable<void> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.put<void>(`${this.base}/comments/${id}`, { content }, { headers: headers });
  }

  deleteComment(id: number): Observable<void> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.delete<void>(`${this.base}/comments/${id}`, { headers: headers});
  }

  // ── ردود ──────────────────────────────────
  addReply(commentId: number, content: string): Observable<void> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.post<void>(`${this.base}/comments/reply`, {  commentId, content }, { headers: headers});
  }

  // ── تفاعل ─────────────────────────────────
  react(commentId: number, isLike: boolean): Observable<void> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.post<void>(`${this.base}/comments/react`, { commentId, isLike }, { headers: headers });
  }

  // ── تقييم ─────────────────────────────────
  getRatingStats(productId: number): Observable<RatingStats> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<RatingStats>(`${this.base}/ratings/product/${productId}`, { headers: headers });
  }

  submitRating(productId: number, stars: number): Observable<void> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.post<void>(`${this.base}/ratings`, { productId, stars }, { headers: headers });
  }
}
