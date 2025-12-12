import { HttpClient, HttpHeaders } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { MainProductsFilterModel, MainProductsModel } from '../model-view/Main_products_model';
import { Observable } from 'rxjs';
import { OptionModel, OptionValueModel,  ProductResultItemDto, SearchFilterModel, SearchProductResultDto, SubProductModel } from '../model-view/product_model';
import { admainModel } from '../model-view/admain_model';

@Injectable({
  providedIn: 'root'
})
export class MainProductsService {
  [x: string]: any;
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن

  private http = inject(HttpClient);
  private mainProductsUrl = 'https://localhost:44343/api/Products/listProducts'
  private CreateModelUrl = 'https://localhost:44343/api/Products/Create'
  private EditModelUrl ='https://localhost:44343/api/Products/Edit'
  private OptionListlUrl ='https://localhost:44343/api/Products/option'
  private subProductlUrl ='https://localhost:44343/api/Products/getsubProducts'
  private OptionValuesListlUrl ='https://localhost:44343/api/Products/optionValues'
  private ProductsSearchlUrl = 'https://localhost:44343/api/products/search'
  private ProductsCreateUrl = 'https://localhost:44343/api/products/CreateProduct'
  private getProductUrl = 'https://localhost:44343/api/products/GetProduct'
  private UpdateProductUrl ='https://localhost:44343/api/products/UpdateProduct'
  private admainUrl = 'https://localhost:44343/api/Admin/listAdmins '
  private DeleteUrl ='https://localhost:44343/api/Products/Delete'

  mainProducts(mainProductInput: MainProductsFilterModel): Observable<MainProductsModel[]> {
    return this.http.post<MainProductsModel[]>(this.mainProductsUrl, mainProductInput);

  } 
  mainProductCreate(mainProductInput: MainProductsModel): Observable<any> {
    return this.http.post<any>(this.CreateModelUrl, mainProductInput);

  } 
  mainProductEdit(mainProductInput: MainProductsModel): Observable<any> {
    return this.http.post<any>(this.EditModelUrl, mainProductInput);

  } 

  getOptionSelect() {
    return this.http.get<OptionModel[]>(this.OptionListlUrl);


  }
  subProductsSelect() {
    return this.http.get<SubProductModel[]>(this.subProductlUrl);


  }
  admainsSelect() {
    return this.http.get<admainModel[]>(this.admainUrl);


  }
  getOptionValuesSelect() {
    return this.http.get<OptionValueModel[]>(this.OptionValuesListlUrl);


  }
  searchProduct(searchFilter: SearchFilterModel) {
    return this.http.post <SearchProductResultDto<ProductResultItemDto>>(this.ProductsSearchlUrl, searchFilter);

  }
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }
  createProduct(product: FormData): Observable<any> {
    const token = this.getToken();

    const headers = new HttpHeaders({

      Authorization: `Bearer ${token}`
    });

    return this.http.post<any>(
      this.ProductsCreateUrl,
      product,
      { headers }
    );
  
}

  getProduct(id: number): Observable<any> {
    return this.http.get<any>(this.getProductUrl +'/'+id);
  }

  UpdateProduct(product: FormData): Observable<any> {
    return this.http.post<any>(this.UpdateProductUrl, product);
  }

  deleteMainProduct(id: number): Observable<any> {
    return this.http.get<any>(this.DeleteUrl+ '/' + id);
  }



  constructor() { }









}
