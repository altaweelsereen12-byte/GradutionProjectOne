import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { MainProductsFilterModel, MainProductsModel } from '../model-view/Main_products_model';
import { Observable } from 'rxjs';

@Injectable({
  providedIn: 'root'
})
export class MainProductsService {
  private http = inject(HttpClient);
  private mainProductsUrl ='https://localhost:44343/api/Products/listProducts'

  mainProducts(mainProductInput: MainProductsFilterModel): Observable<MainProductsModel[]> {
    return this.http.post<MainProductsModel[]>(this.mainProductsUrl, mainProductInput);

  } 

  

  constructor() { }








}
