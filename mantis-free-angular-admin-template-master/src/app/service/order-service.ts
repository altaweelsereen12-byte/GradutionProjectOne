import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { OrderItemModel, PagedOrdersModel } from "../model-view/order_model";
import { Observable } from "rxjs";

@Injectable({
  providedIn: 'root'
})
export class OrderService {
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن
   private apiUrl = 'https://meryamtest-001-site1.etempurl.com/api/orders';
 // private apiUrl = 'https://localhost:44343/api/orders';
  private http = inject(HttpClient);

  getPagedOrders(page: number, pageSize: number) {
    return this.http.get<PagedOrdersModel>(`${this.apiUrl}/orders?page=${page}&pageSize=${pageSize}`);
  }

  getOrderItems(orderId: number) {
    return this.http.get<OrderItemModel[]>(`${this.apiUrl}/orderItems/${orderId}`);
  }

  updateOrderStatus(orderId: number, status: number, cancelReason?: string): Observable<any> {
    return this.http.put(`${this.apiUrl}/updateOrderStatus/${orderId}`, { status, cancelReason });
  }


}
