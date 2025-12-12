import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class SubProductService {
  private baseUrl = 'http://localhost:5017/api/SubProducts';

  constructor(private http: HttpClient) { }

  // جلب السب برودكت حسب المين برودكت
  getAll(mainProductId: number): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/list/${mainProductId}`);
  }

  // إضافة سب برودكت
  add(model: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/add`, model);
  }

  // تعديل سب برودكت
  edit(model: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/edit`, model);
  }
}
