import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class SubProductService {
  private baseUrl = 'http://localhost:44343/api/Products';

  private http = inject(HttpClient);

 
}
