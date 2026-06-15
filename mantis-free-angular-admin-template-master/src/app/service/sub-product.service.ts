import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';

@Injectable({
  providedIn: 'root'
})
export class SubProductService {
  private baseUrl = 'https://meryamtest-001-site1.atempurl.com/api/Products';

  private http = inject(HttpClient);

 
}
