import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { MainProductsFilterModel, MainProductsModel } from '../model-view/Main_products_model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MainProductsService {
  private http = inject(HttpClient);
  private mainProductsUrl = 'https://localhost:44343/api/Products/listProducts'
  private CreateModelUrl = 'https://localhost:44343/api/Products/Create'
  private EditModelUrl ='https://localhost:44343/api/Products/Edit'
  mainProducts(mainProductInput: MainProductsFilterModel): Observable<MainProductsModel[]> {
    return this.http.post<MainProductsModel[]>(this.mainProductsUrl, mainProductInput);

  } 
  mainProductCreate(mainProductInput: MainProductsModel): Observable<any> {
    return this.http.post<any>(this.CreateModelUrl, mainProductInput);

  } 
  mainProductEdit(mainProductInput: MainProductsModel): Observable<any> {
    return this.http.post<any>(this.EditModelUrl, mainProductInput);

  } 

  

  constructor() { }








}
