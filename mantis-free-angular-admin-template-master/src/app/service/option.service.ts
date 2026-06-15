import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class OptionService {
  private apiUrl = 'https://meryamtest-001-site1.etempurl.com/api/Option'; // عدّل الـ URL حسب المشروع

  constructor(private http: HttpClient) { }

  // جلب جميع الخيارات مع البحث
  getOptions(search?: string): Observable<any[]> {
    const params = search ? { search } : {};
    return this.http.get<any[]>(this.apiUrl, { params });
  }

  // إضافة خيار جديد
  addOption(option: any): Observable<any> {
    return this.http.post<any>(this.apiUrl, option);
  }

  // تعديل خيار موجود
  updateOption(id: number, option: any): Observable<any> {
    return this.http.put<any>(`${this.apiUrl}/${id}`, option);
  }

  // حذف منطقي
  deleteOption(id: number): Observable<any> {
    return this.http.delete<any>(`${this.apiUrl}/${id}`);
  }
}
