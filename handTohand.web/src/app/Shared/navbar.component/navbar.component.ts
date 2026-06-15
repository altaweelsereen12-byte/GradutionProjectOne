/* eslint-disable no-debugger */
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { UserLoginModel, UserRegisterModel, UserToken, changepasswordModel } from '../../model/register-model';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';
import jwtDecode from 'jwt-decode';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [RouterModule, FormsModule, CommonModule, NzSpinModule, HttpClientModule],
  templateUrl: './navbar.component.html',
  styleUrl: './navbar.component.scss',
})
export class NavbarComponent {
  isLogin = true;
  isforgot = false;
  registerModel: UserRegisterModel = new UserRegisterModel();
  loginModel: UserLoginModel = new UserLoginModel();

  resetInput: changepasswordModel = new changepasswordModel();
  isSend: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"
  isChangeTrue: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"
  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  isLoadingSearch = false;
  private router = inject(Router);
  user: UserToken = new UserToken();
  isLogged: boolean = false;
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن
  toggleAuth() {
    this.isforgot = false;
    this.isChangeTrue = false;
    this.isLogin = !this.isLogin;
  }
  toggleForgotPass() {
    this.isforgot = !this.isforgot

  }
  ngOnInit() {
    this.user = this.getLoggedInUser();
    if (this.user != null && this.user.sub) {
      this.isLogged = true;
    }
    console.log(" this.user")
    console.log(this.user)
  }

  register() {
    if (this.registerModel.password !== this.registerModel.confirmPassword) {
      this.toastr.error("Passwords do not match!")
      return;
    }
    this.isLoadingSearch = true;

    this.http.post<any>('https://meryamtest-001-site1.etempurl.com/api/UserAuth/register', this.registerModel)
      .subscribe({
        next: (res) => {
          debugger
          this.isLoadingSearch = false;

          if (res != null && res.success) {

            this.isLogin = true;
            this.toastr.error(res.message)

          } else {
            this.isLoadingSearch = false;

            this.toastr.error(res.message)

          }
        },
        error: (err) => {

          this.isLoadingSearch = false;
          if (err.error?.errors) {
            // جمع جميع رسائل الأخطاء في مصفوفة واحدة
            const messages = Object.values(err.error.errors)
              .flat()
              .join('\n');

            this.toastr.error(messages, '❌ Register failed');
          } else {
            this.toastr.error('❌ Register failed', err.error?.message || '');
          }

          console.log(err);
        }
      });
  }

  isLoggedIn(): boolean {
    return !!this.getToken();
  }
  getLoggedInUser(): UserToken | null {
    const token = this.getToken();
    if (!token) return null;

    try {
      const decoded = jwtDecode<UserToken>(token);
      return decoded;
    } catch {
      return null;
    }
  }
  createLogin() {
    this.isLoadingSearch = true;

    this.http.post<any>('https://meryamtest-001-site1.etempurl.com/api/UserAuth/login', this.loginModel)
      .subscribe({
        next: (res) => {
          this.isLoadingSearch = false;

          if (res != null && res.success && res.token) {
            localStorage.setItem(this.tokenKey, res.token); // حفظ التوكن بعد تسجيل الدخول

            this.router.navigate(['/home']); // change to your route
          } else {
            this.isLoadingSearch = false;

            this.toastr.error(res.message)

          }
        },
        error: (err) => {
          this.isLoadingSearch = false;
          console.log(err)
          this.toastr.error('❌ login failed', err.error.message)
        }
      });


  }



  forgotpassword() {
    //this.router.navigate(['/forgot-password']);
  }


  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }
  logout() {
    localStorage.removeItem(this.tokenKey);
    this.router.navigate(['/home']); // change to your route


  }


  verificationcode() {
    this.isLoadingSearch = true;

    this.http.post<any>('https://meryamtest-001-site1.etempurl.com/api/UserAuth/SendVerificationCode', this.resetInput).
      subscribe({
        next: (res) => {
          this.isLoadingSearch = false;

          if (res && res.success) {

            this.isSend = true;
          } else {
            this.isLoadingSearch = false;

            this.toastr.error(res.message)

          }
        },
        error: (err) => {
          this.isLoadingSearch = false;
          this.toastr.error(err.error.error)
          console.error('❌ Registration failed', err)
        }
      });
  }

  changePassword() {
    this.isLoadingSearch = true;

    this.http.post<any>('https://meryamtest-001-site1.etempurl.com/api/UserAuth/changePassword', this.resetInput).subscribe({
      next: (res) => {
        this.isLoadingSearch = false;

        if (res && res.success) {
          this.isSend = true;
          this.isChangeTrue = true;
        } else {
          this.isLoadingSearch = false;

          this.toastr.error(res.message)

        }
      },
      error: (err) => {
        this.isLoadingSearch = false;
        this.toastr.error(err.error.error)
        console.error('❌ Registration failed', err)
      }
    });
  }
  searchQuery = '';

  goToSearch() {
    if (this.searchQuery.trim())
      this.router.navigate(['/search'], { queryParams: { q: this.searchQuery } });
  }

  onSearchKeyup(e: KeyboardEvent) {
    if (e.key === 'Enter') this.goToSearch();
  }

}
