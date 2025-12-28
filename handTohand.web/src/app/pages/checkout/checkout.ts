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
  selector: 'app-checkout',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  templateUrl: './checkout.html',
  styleUrl: './checkout.scss',
  standalone: true
})
export class Checkout {
  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  route = inject(ActivatedRoute);
  loggedInService = inject(LogedinService);
  router = inject(Router);

  user: any;
  cartItems: any[] = [];
  isLoadingSearch = false;

  subtotal: number = 0;
  ngOnInit(): void {

    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before Add To Cart');
      return
    }
    this.getCart();
    this.getUser();

  }
  checkoutModel = {
    country: 'Jordan',
    firstName: '',
    lastName: '',
    address: '',
    state: '',
    postal: '',
    email: '',
    phone: '',
    orderNotes: ''
  };

  placeOrder() {
    if (!this.checkoutModel.firstName ||
      !this.checkoutModel.lastName ||
      !this.checkoutModel.address ||
      !this.checkoutModel.email ||
      !this.checkoutModel.phone||
      !this.checkoutModel.postal ||
      !this.checkoutModel.state) {
      this.toastr.error('Please fill in all required fields');
      return;
    }

    const orderData = {
      userId: this.user.id,
      shoppingAddress: this.checkoutModel.address,
      state: this.checkoutModel.state,
      postal: this.checkoutModel.postal,
      orderNote: this.checkoutModel.orderNotes,
      items: this.cartItems
    };

    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;

    this.http.post(`https://localhost:44343/api/orders/create`, orderData, {
      headers: headers
    }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;

        if (res != null && res.success) {

          this.toastr.success("your order has been created successfully");
          this.router.navigate(['/profile']); // أو أي route تاني
        } if (res != null && !res.success) {

          this.toastr.error(res.message);

        }
      },
      error: () => {
        this.isLoadingSearch = false;

        this.toastr.error('failed to create the order , try again later  ');
      }
    });

  }


  getUser() {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;

    this.http.get(`https://localhost:44343/api/cart/userDetails`, {
      headers: headers,
    }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;

        this.user = res;
        this.checkoutModel.firstName = this.user.firstName;
        this.checkoutModel.lastName = this.user.lastName;
        this.checkoutModel.phone = this.user.mobileNumber;
        this.checkoutModel.email = this.user.email;
      },
      error: () => {
        this.isLoadingSearch = false;

        this.toastr.error('faild to load data,try again later ');
      }
    });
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

        this.toastr.error('failed to load cart, try again later');
      }
    });
  }
  calculateSubtotal() {
    this.subtotal = this.cartItems.reduce((acc, item) => acc + (item.quantity * item.unitPrice), 0);
  }


}
