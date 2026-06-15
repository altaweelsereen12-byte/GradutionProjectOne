// src/app/services/service-comments.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Observable } from 'rxjs';
import { ServiceCommentDto, ServiceRatingStatsDto } from './Services';


@Injectable({ providedIn: 'root' })
export class ServiceCommentsService {
  private base = 'https://meryamtest-001-site1.etempurl.com/api/service-comments';
  private http = inject(HttpClient);

  private authHeaders(): HttpHeaders {
    const token = localStorage.getItem('jwtToken') ?? '';
    return new HttpHeaders({ Authorization: `Bearer ${token}` });
  }

  // ── Comments ─────────────────────────────────────────────────

  getComments(serviceId: number): Observable<ServiceCommentDto[]> {
    return this.http.get<ServiceCommentDto[]>(
      `${this.base}/${serviceId}/comments`,
      { headers: this.authHeaders() }
    );
  }

  addComment(serviceId: number, content: string): Observable<any> {
    return this.http.post(
      `${this.base}/${serviceId}/comments`,
      { content },
      { headers: this.authHeaders() }
    );
  }

  deleteComment(commentId: number): Observable<any> {
    return this.http.delete(`${this.base}/comments/${commentId}`, {
      headers: this.authHeaders(),
    });
  }

  // ── Replies ───────────────────────────────────────────────────

  addReply(commentId: number, content: string): Observable<any> {
    return this.http.post(
      `${this.base}/comments/${commentId}/replies`,
      { content },
      { headers: this.authHeaders() }
    );
  }

  // ── Reactions ─────────────────────────────────────────────────

  react(commentId: number, isLike: boolean): Observable<any> {
    return this.http.post(
      `${this.base}/comments/${commentId}/react`,
      { isLike },
      { headers: this.authHeaders() }
    );
  }

  // ── Ratings ───────────────────────────────────────────────────

  getRatingStats(serviceId: number): Observable<ServiceRatingStatsDto> {
    return this.http.get<ServiceRatingStatsDto>(
      `${this.base}/${serviceId}/ratings`,
      { headers: this.authHeaders() }
    );
  }

  submitRating(serviceId: number, stars: number): Observable<any> {
    return this.http.post(
      `${this.base}/${serviceId}/ratings`,
      { stars },
      { headers: this.authHeaders() }
    );
  }
}
