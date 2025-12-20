import { HttpClient, HttpClientModule, HttpHeaders } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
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
  loggedInService = inject(LogedinService);
  cartItems: any[] = [];

  subtotal: number = 0;

  ngOnInit(): void {

    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before Add To Cart');
      return
    }
    this.getCart();

  }

  getCart() {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.http.get(`https://localhost:44343/api/cart/cartItem`, {
      headers: headers,
    }).subscribe({
      next: (res: any) => {
        this.cartItems = res.items || []; // استخراج العناصر من الـ object
        console.log(this.cartItems);
        this.calculateSubtotal()
      },
      error: () => {
        this.toastr.error('فشل تحميل السلة');
      }
    });
  }
  calculateSubtotal() {
    this.subtotal = this.cartItems.reduce((acc, item) => acc + (item.quantity * item.unitPrice), 0);
  }

  increaseQuantity(item: any) {
    item.quantity++;
    this.calculateSubtotal();
    // هنا يمكن إرسال تحديث الكمية للـ API
  }

  decreaseQuantity(item: any) {
    if (item.quantity > 1) {
      item.quantity--;
      this.calculateSubtotal();
      // هنا يمكن إرسال تحديث الكمية للـ API
    }
  }

  removeItem(item: any) {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before Add To Cart');
      return
    }
    this.http.get(`https://localhost:44343/api/cart/remove`, {
      headers: headers,
    }).subscribe({
      next: () => {
        this.cartItems = this.cartItems.filter(ci => ci.id !== item.id);
        this.calculateSubtotal();
        this.toastr.success('تم حذف العنصر من السلة');
      },
      error: () => this.toastr.error('فشل حذف العنصر')
    });
  }
  getImageUrl(base64: string): string {
    if (!base64) return '';
    const prefix =
      base64.startsWith('iVBOR') ? 'png' :
        base64.startsWith('/9j/') ? 'jpeg' :
          base64.startsWith('UklGR') ? 'webp' : 'png';

    return `data:image/${prefix};base64,${base64}`;
  }
  updateCartItem(item: any) {
    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You must login before updating the cart');
      return;
    }

    const token = this.loggedInService.getToken();
    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

    this.http.put(`https://localhost:44343/api/cart/update/${item.id}`, { quantity: item.quantity }, { headers })
      .subscribe({
        next: (res) => {
          this.toastr.success('تم تحديث السلة');
          this.calculateSubtotal(); // إعادة حساب الإجمالي بعد التحديث
        },
        error: () => this.toastr.error('فشل تحديث السلة')
      });
  }

  // مثال: زر Update Cart لكل السلة
  updateAllCartItems() {
    this.cartItems.forEach(item => {
      this.updateCartItem(item);
    });
  }

}
