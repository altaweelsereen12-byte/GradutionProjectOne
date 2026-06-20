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
  //[x: string]: any;
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن

  private http = inject(HttpClient);
  private mainProductsUrl = 'https://meryamtest-001-site1.etempurl.com/api/Products/listProducts'
  private CreateModelUrl = 'https://meryamtest-001-site1.etempurl.com/api/Products/Create'
  private EditModelUrl ='https://meryamtest-001-site1.etempurl.com/api/Products/Edit'
  private OptionListlUrl ='https://meryamtest-001-site1.etempurl.com/api/Products/option'
  private subProductlUrl ='https://meryamtest-001-site1.etempurl.com/api/Products/getsubProducts/'
  private OptionValuesListlUrl ='https://meryamtest-001-site1.etempurl.com/api/Products/optionValues'
  private ProductsSearchlUrl = 'https://meryamtest-001-site1.etempurl.com/api/products/search'
  //private ProductsSearchlUrl = 'https://meryamtest-001-site1.etempurl.com/api/products/search'
  private ProductsCreateUrl = 'https://meryamtest-001-site1.etempurl.com/api/products/CreateProduct'
  private getProductUrl = 'https://meryamtest-001-site1.etempurl.com/api/products/GetProduct'
  //private UpdateProductUrl ='https://localhost:44343/api/products/UpdateProduct'
  private UpdateProductUrl ='https://meryamtest-001-site1.etempurl.com/api/products/UpdateProduct'
  private admainUrl = 'https://meryamtest-001-site1.etempurl.com/api/Admin/listAdmins '
  private DeleteUrl ='https://meryamtest-001-site1.etempurl.com/api/Products/Delete'
  private mainProductListUrl ='https://meryamtest-001-site1.etempurl.com/api/Products/mainProductList'
  private baseUrl = 'https://meryamtest-001-site1.etempurl.com/api/products';
  private deleteProductlUrl = 'https://meryamtest-001-site1.etempurl.com/api/products/deleteProduct/';

  //// عناوين الـ API
  //private readonly mainProductsUrl = `${environment.apiUrl}Products/listProducts`;
  //private readonly createProductUrl = `${environment.apiUrl}Products/Create`;
  //private readonly editProductUrl = `${environment.apiUrl}Products/Edit`;
  //private readonly deleteProductUrl = `${environment.apiUrl}Products/Delete`;

  // الحصول على قائمة المنتجات
  mainProducts(mainProductInput: MainProductsFilterModel): Observable<MainProductsModel[]> {
    return this.http.post<MainProductsModel[]>(this.mainProductsUrl, mainProductInput);
  }

  
  mainProductCreate(mainProductInput: FormData): Observable<any> {
    return this.http.post<any>(this.CreateModelUrl, mainProductInput);

  } 
  mainProductEdit(mainProductInput: FormData): Observable<any> {
    return this.http.post<any>(this.EditModelUrl, mainProductInput);

  } 

  getOptionSelect() {
    return this.http.get<OptionModel[]>(this.OptionListlUrl);


  }
  getAllMainProduct() {
    return this.http.get<MainProductsModel[]>(this.mainProductListUrl);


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
  deleteProduct(id:number) {
    return this.http.get<any>(this.deleteProductlUrl+id);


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
    return this.http.get<any>(`${this.DeleteUrl}/${id}`);
}


  // جلب السب برودكت حسب المين برودكت
  getAll(id:number=null): Observable<any[]> {
    return this.http.get<any[]>(`${this.baseUrl}/listsubProduct/`+id);
  }

  // إضافة سب برودكت
  add(model: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/addsubProduct`, model);

    //const token = this.getToken();

    //const headers = new HttpHeaders({

    //  Authorization: `Bearer ${token}`
    //});

    //return this.http.post<any>(
    //  `${this.baseUrl}/addsubProduct`,
    //  model,
    //  { headers }
    //)
  }

  // تعديل سب برودكت
  edit(model: any): Observable<any> {
    return this.http.put<any>(`${this.baseUrl}/editsubProduct`, model);
  }
  delete(id: number): Observable<any> {
    return this.http.get<any>(`${this.baseUrl}/deletesubProduct/` + id);
  }

  constructor() { }









}
