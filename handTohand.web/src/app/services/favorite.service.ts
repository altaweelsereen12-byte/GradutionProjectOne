// services/favorites.service.ts
import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpHeaders } from '@angular/common/http';
import { BehaviorSubject, Observable, tap } from 'rxjs';
import jwtDecode from 'jwt-decode';
import { UserToken } from '../model/register-model';
import { FavoriteProductDto, FavoriteResultDto } from '../model/favorite-model';

@Injectable({ providedIn: 'root' })
export class FavoritesService {


  // BehaviorSubject — كل المكونات تسمع التغييرات في real time
  private favoritesSubject = new BehaviorSubject<FavoriteProductDto[]>([]);
  favorites$ = this.favoritesSubject.asObservable();

  // Set للـ IDs — للفحص السريع O(1)
  private favoriteIds = new Set<number>();

  private http = inject(HttpClient);
  private readonly API = 'https://meryamtest-001-site1.etempurl.com/api/favorites';   // غيّر للـ URL الحقيقي إذا لزم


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

  // تحميل المفضلة عند login
  loadFavorites(): Observable<FavoriteProductDto[]> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.get<FavoriteProductDto[]>(this.API, { headers: headers }).pipe(
      tap(favs => {
        this.favoritesSubject.next(favs);
        this.favoriteIds = new Set(favs.map(f => f.productId));
      })
    );
  }

  // toggle — يرجع true إذا أصبح مفضلاً
  toggleFavorite(productId: number): Observable<FavoriteResultDto> {
    const token = this.getToken();

    return this.http.post<FavoriteResultDto>(
      `${this.API}/toggle`,
      { productId },
      {
        headers: {
          Authorization: `Bearer ${token}`
        }
      }
    ).pipe(
      tap(result => {
        const current = this.favoritesSubject.getValue();

        if (result.isFavorite) {
          // ✅ add to set
          this.favoriteIds.add(productId);

          // ⚠️ optional: ensure it's in the list too
          if (!current.some(f => f.productId === productId)) {
            this.favoritesSubject.next([
              ...current,
              { productId } as any // adjust based on your DTO
            ]);
          }

        } else {
          // ✅ remove from set
          this.favoriteIds.delete(productId);

          // ✅ remove from observable list
          this.favoritesSubject.next(
            current.filter(f => f.productId !== productId)
          );
        }
      })
    );
  }

  // فحص سريع بدون HTTP call
  isFavorite(productId: number): boolean {
    return this.favoriteIds.has(productId);
  }

  // حذف من البروفايل
  removeFavorite(productId: number): Observable<void> {
    const token = this.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    return this.http.delete<void>(`${this.API}/${productId}`, { headers: headers }).pipe(
      tap(() => {
        this.favoriteIds.delete(productId);
        this.favoritesSubject.next(
          this.favoritesSubject.getValue().filter(f => f.productId !== productId)
        );
      })
    );
  }

  // تصفير عند logout
  clearFavorites(): void {
    this.favoritesSubject.next([]);
    this.favoriteIds.clear();
  }
}
