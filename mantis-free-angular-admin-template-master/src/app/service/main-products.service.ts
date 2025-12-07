import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { MainProductsFilterModel, MainProductsModel } from '../model-view/Main_products_model';
import { Observable } from 'rxjs';
import { environment } from '../../environments/environment';

@Injectable({
  providedIn: 'root'
})
export class MainProductsService {
  private http = inject(HttpClient);

  // عناوين الـ API
  private readonly mainProductsUrl = `${environment.apiUrl}Products/listProducts`;
  private readonly createProductUrl = `${environment.apiUrl}Products/Create`;
  private readonly editProductUrl = `${environment.apiUrl}Products/Edit`;
  private readonly deleteProductUrl = `${environment.apiUrl}Products/Delete`;

  // الحصول على قائمة المنتجات
  mainProducts(mainProductInput: MainProductsFilterModel): Observable<MainProductsModel[]> {
    return this.http.post<MainProductsModel[]>(this.mainProductsUrl, mainProductInput);
  }

  // إنشاء منتج جديد
  mainProductCreate(mainProductInput: MainProductsModel): Observable<any> {
    return this.http.post<any>(this.createProductUrl, mainProductInput);
  }

  // تعديل منتج موجود
  mainProductEdit(mainProductInput: MainProductsModel): Observable<any> {
    return this.http.post<any>(this.editProductUrl, mainProductInput);
  }

  // حذف منتج
  mainProductDelete(id: number): Observable<any> {
    return this.http.post<any>(this.deleteProductUrl, { id });
  }
}