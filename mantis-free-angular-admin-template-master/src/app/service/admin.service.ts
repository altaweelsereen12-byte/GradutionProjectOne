import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { AdminDto } from '../model-view/admin.model';

@Injectable({
  providedIn: 'root'
})
export class AdminService {

  private apiUrl = 'https://meryamtest-001-site1.etempurl.com/api/Admin';

  private http = inject(HttpClient);

  /** 🟦 جلب بيانات الإدمن عبر ID */
  getAdminById(id: number): Observable<AdminDto> {
    return this.http.get<AdminDto>(`${this.apiUrl}/getAdmin/${id}`);
  }

  /** 🟩 تحديث بيانات الإدمن */
  updateAdmin(id: number, admin: AdminDto): Observable<AdminDto> {
    return this.http.put<AdminDto>(`${this.apiUrl}/updateAdmin/${id}`, admin);
  }      
       
  /** 🟧 إنشاء إدمن جديد */
  createAdmin(admin: AdminDto): Observable<AdminDto> {
    return this.http.post<AdminDto>(`${this.apiUrl}/createAdmin`, admin);
  }
/** جلب كل الأدمنات */
getAdmins(): Observable<AdminDto[]> {
  return this.http.get<AdminDto[]>(`${this.apiUrl}/listAdmins`);
}

/** حذف إدمن */
deleteAdmin(id: number): Observable<any> {
  return this.http.delete(`${this.apiUrl}/deleteAdmin/${id}`);
}


}
