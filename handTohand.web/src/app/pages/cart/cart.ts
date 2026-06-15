import { HttpClient, HttpClientModule, HttpHeaders } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { LogedinService } from '../../services/logedin.service';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzSpinModule } from 'ng-zorro-antd/spin';

@Component({
  selector: 'app-cart',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  templateUrl: './cart.html',
  styleUrl: './cart.scss',
  standalone: true
})
export class Cart {
  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  route = inject(ActivatedRoute);
  router = inject(Router);
  loggedInService = inject(LogedinService);

  cartItems: any[] = [];
  isLoadingSearch = false;
  subtotal: number = 0;

  ngOnInit(): void {
    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before Add To Cart');
      return;
    }
    this.getCart();
  }

  // ─────────────────────────────────────────
  // جلب السلة
  // ─────────────────────────────────────────
 
  getCart() {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
 
    this.isLoadingSearch = true;
    this.http.get(`https://meryamtest-001-site1.etempurl.com/api/cart/cartItem`, {
      headers: headers,
    }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;
        this.cartItems = res.items || [];
        this.calculateSubtotal();
      },
      error: () => {
        this.isLoadingSearch = false;
        this.toastr.error('Failed, try again later');
      }
    });
  }

  // ─────────────────────────────────────────
  // حساب المجموع — يشمل المنتجات والخدمات
  // ─────────────────────────────────────────
  calculateSubtotal() {
    this.subtotal = this.cartItems.reduce(
      (acc, item) => acc + (item.quantity * item.unitPrice), 0
    );
  }

  // ─────────────────────────────────────────
  // هل العنصر خدمة؟
  // ─────────────────────────────────────────
  isService(item: any): boolean {
    return item.isService === true;
  }

  // ─────────────────────────────────────────
  // زيادة الكمية — فقط للمنتجات
  // ─────────────────────────────────────────
  increaseQuantity(item: any) {
    if (this.isService(item)) return;
    item.quantity++;
    this.updateCartItem(item);
  }

  // ─────────────────────────────────────────
  // تقليل الكمية — فقط للمنتجات
  // ─────────────────────────────────────────
  decreaseQuantity(item: any) {
    if (this.isService(item)) return;
    if (item.quantity > 1) {
      item.quantity--;
      this.updateCartItem(item);
    }
  }

  // ─────────────────────────────────────────
  // حذف عنصر — يشمل المنتجات والخدمات
  // ─────────────────────────────────────────
  removeItem(item: any) {
    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before');
      return;
    }
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;
    this.http.delete(`https://meryamtest-001-site1.etempurl.com/api/cart/remove/${item.id}`, {
      headers: headers,
    }).subscribe({
      next: () => {
        this.isLoadingSearch = false;
        this.cartItems = this.cartItems.filter(ci => ci.id !== item.id);
        this.calculateSubtotal();
        this.toastr.success('Item removed successfully');
      },
      error: () => {
        this.isLoadingSearch = false;
        this.toastr.error('Failed to remove item, try again later');
      }
    });
  }

  // ─────────────────────────────────────────
  // تحديث كمية منتج — لا يُستدعى للخدمات
  // ─────────────────────────────────────────
  updateCartItem(item: any) {
    if (this.isService(item)) return;

    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You must login before updating the cart');
      return;
    }

    const token = this.loggedInService.getToken();
    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;
    this.http.put(
      `https://meryamtest-001-site1.etempurl.com/api/cart/update/${item.id}`,
      { quantity: item.quantity }, { headers }
    ).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;
        if (res?.success) {
          this.calculateSubtotal();
          this.getCart();
          this.toastr.success('Cart updated successfully');
        } else {
          this.getCart();
          this.toastr.error(res.message);
        }
      },
      error: () => {
        this.isLoadingSearch = false;
        this.toastr.error('Failed to update cart, try again later');
      }
    });
  }

  // ─────────────────────────────────────────
  // تحديث كل المنتجات — يتجاهل الخدمات
  // ─────────────────────────────────────────
  updateAllCartItems() {
    this.cartItems
      .filter(item => !this.isService(item))
      .forEach(item => this.updateCartItem(item));
  }

  // ─────────────────────────────────────────
  // تحويل base64 لصورة
  // ─────────────────────────────────────────
  getImageUrl(base64: string): string {
    if (!base64) return '';
    const prefix =
      base64.startsWith('iVBOR') ? 'png' :
        base64.startsWith('/9j/') ? 'jpeg' :
          base64.startsWith('UklGR') ? 'webp' : 'png';
    return `data:image/${prefix};base64,${base64}`;
  }
}
