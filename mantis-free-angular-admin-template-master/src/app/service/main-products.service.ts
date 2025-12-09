import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { MainProductsFilterModel, MainProductsModel } from '../model-view/Main_products_model';
import { Observable } from 'rxjs';
import { OptionModel, OptionValueModel,  ProductCreateDto, ProductResultItemDto, SearchFilterModel, SearchProductResultDto } from '../model-view/product_model';

@Injectable({
  providedIn: 'root'
})
export class MainProductsService {
  [x: string]: any;
  private http = inject(HttpClient);
  private mainProductsUrl = 'https://localhost:44343/api/Products/listProducts'
  private CreateModelUrl = 'https://localhost:44343/api/Products/Create'
  private EditModelUrl ='https://localhost:44343/api/Products/Edit'
  private OptionListlUrl ='https://localhost:44343/api/Products/option'
  private OptionValuesListlUrl ='https://localhost:44343/api/Products/optionValues'
  private ProductsSearchlUrl = 'https://localhost:44343/api/products/search'
  private ProductsCreateUrl = 'https://localhost:44343/api/products/CreateProduct'
  private getProductUrl = 'https://localhost:44343/api/products/GetProduct'
  private UpdateProductUrl ='https://localhost:44343/api/products/UpdateProduct'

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
  getOptionValuesSelect() {
    return this.http.get<OptionValueModel[]>(this.OptionValuesListlUrl);


  }
  searchProduct(searchFilter: SearchFilterModel) {
    return this.http.post <SearchProductResultDto<ProductResultItemDto>>(this.ProductsSearchlUrl, searchFilter);

  }

  createProduct(product: ProductCreateDto): Observable<any> {
    return this.http.post<any>(this.ProductsCreateUrl, product);
  }

  getProduct(id: number): Observable<any> {
    return this.http.get<any>(this.getProductUrl +'/'+id);
  }

  UpdateProduct(product: ProductCreateDto): Observable<any> {
    return this.http.post<any>(this.UpdateProductUrl, product);
  }


  constructor() { }









}
