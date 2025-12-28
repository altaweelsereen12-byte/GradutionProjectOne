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
      return
    }
    this.getCart();

  }

  getCart() {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;
    this.http.get(`https://localhost:44343/api/cart/cartItem`, {
      headers: headers,
    }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;

        this.cartItems = res.items || []; // استخراج العناصر من الـ object
        console.log(this.cartItems);
        this.calculateSubtotal()
      },
      error: () => {
        this.isLoadingSearch = false;

        this.toastr.error('failed,try again later');
      }
    });
  }
  calculateSubtotal() {
    this.subtotal = this.cartItems.reduce((acc, item) => acc + (item.quantity * item.unitPrice), 0);
  }

  increaseQuantity(item: any) {
    item.quantity++;
    this.updateCartItem(item);
    // هنا يمكن إرسال تحديث الكمية للـ API
  }

  decreaseQuantity(item: any) {
    if (item.quantity > 1) {
      item.quantity--;
      this.updateCartItem(item);

      //this.calculateSubtotal();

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
    this.isLoadingSearch = true;

    this.http.delete(`https://localhost:44343/api/cart/remove/${item.id}`, {
      headers: headers,
    }).subscribe({
      next: () => {
        this.isLoadingSearch = false;

        this.cartItems = this.cartItems.filter(ci => ci.id !== item.id);
        this.calculateSubtotal();
        this.toastr.success('item has been deleted successfuly');
      },
      error: () => {
        this.isLoadingSearch = false;

        this.toastr.error('failed to delet the item, try again later')
      }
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
    this.isLoadingSearch = true;

    this.http.put(`https://localhost:44343/api/cart/update/${item.id}`, { quantity: item.quantity }, { headers })
      .subscribe({
        next: (res:any) => {
          this.isLoadingSearch = false;
          if (res != null && res.success) {
            this.calculateSubtotal(); // إعادة حساب الإجمالي بعد التحديث
            this.getCart();
            this.toastr.success('cart has been updated successfully');

          }
          else {
            this.getCart();

            this.toastr.error(res.message);

          }
        },
        error: () => {
          this.isLoadingSearch = false;
          this.toastr.error('failed to update cart, try again later')
        }
      });
  }

  // مثال: زر Update Cart لكل السلة
  updateAllCartItems() {
    this.cartItems.forEach(item => {
      this.updateCartItem(item);
    });
  }

}
