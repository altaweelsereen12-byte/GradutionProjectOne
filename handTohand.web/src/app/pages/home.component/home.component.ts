import { HttpClient, HttpClientModule } from '@angular/common/http';
import { AfterViewInit, Component, inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { UserLoginModel, UserRegisterModel, UserToken, changepasswordModel, topProduct } from '../../model/register-model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import jwtDecode from 'jwt-decode';
import { ActivatedRoute } from '@angular/router';
import { FavoritesService } from '../../services/favorite.service';

declare var tns: any;

@Component({
  selector: 'app-home.component',
  imports: [RouterModule, FormsModule, CommonModule, NzSpinModule, HttpClientModule],
  standalone: true,
  providers: [FavoritesService],
  templateUrl: './home.component.html',
  styleUrl: './home.component.scss',
})
export class HomeComponent implements AfterViewInit {
  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  favoritesService = inject(FavoritesService);
  isLoadingSearch = false;
  private router = inject(Router);
  private route = inject(ActivatedRoute);
  user: UserToken = new UserToken();
  isLogged: boolean = false;
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن
  topProducts: topProduct[] = []
  mainProducts: any;
  ngOnInit() {
    this.user = this.getLoggedInUser();
    if (this.user != null && this.user.sub) {
      this.isLogged = true;
    }
    console.log(" this.user")
    console.log(this.user)
    this.getTopProduct()
    this.getMainProduct();
    this.getFeaturedServices();

  }
  isLogin = true;
  isforgot = false;
  registerModel: UserRegisterModel = new UserRegisterModel();
  loginModel: UserLoginModel = new UserLoginModel();

  resetInput: changepasswordModel = new changepasswordModel();
  isSend: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"
  isChangeTrue: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"

  toggleAuth() {
    this.isforgot = false;
    this.isChangeTrue = false;
    this.isLogin = !this.isLogin;
  }
  toggleForgotPass() {
    this.isforgot = !this.isforgot
    this.isLogin = false;
    this.isChangeTrue = false;


  }
  featuredServices: any[] = [];
  isLoadingServices = false;

// في ngOnInit أضف:

  getMainProduct() {
    this.isLoadingSearch = true;

    this.http
      .get<any>('https://meryamtest-001-site1.etempurl.com/api/products/mainProductListForUser')
      .subscribe(res => {
        this.isLoadingSearch = false;
        this.mainProducts = res;

        // بعد تحميل البيانات، نفّذ الـ slider
        setTimeout(() => {
          tns({
            container: '.testimonial-slider',
            items: 1,
            slideBy: 'page',
            autoplay: false,
            controls: true,
            controlsContainer: '#testimonial-nav',
            nav: false,
            autoplayButtonOutput: false
          });
        }, 0);
      });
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
            this.toastr.success(res.message)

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

            window.location.reload();
            this.favoritesService.loadFavorites().subscribe();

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
  reloadRoute() {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/home', { skipLocationChange: true }).then(() => {
      this.router.navigateByUrl(currentUrl);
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
    this.favoritesService.clearFavorites();
    this.reloadComponent()

  }


  reloadComponent(): void {
    const currentUrl = this.router.url;
    this.router.navigateByUrl('/', { skipLocationChange: true }).then(() => {
      this.router.navigate([currentUrl]);
    });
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



  getTopProduct() {
    this.isLoadingSearch = true;

    this.http.get<any>('https://meryamtest-001-site1.etempurl.com/api/admin/dashboard/topProducts')
      .subscribe({
        next: (res) => {
          this.isLoadingSearch = false;

          if (res != null) {
            this.topProducts = res;
          } else {
            this.isLoadingSearch = false;


          }
        },
        error: (err) => {
          this.isLoadingSearch = false;
          this.toastr.error('❌ failed', err.error.message)
        }
      });


  }
  getImageUrl(base64: string): string {
    let prefix = 'data:image/';
    if (base64) {
      if (base64.startsWith('iVBORw0KGgo')) {
        prefix += 'png';
      } else if (base64.startsWith('/9j/')) {
        prefix += 'jpeg';
      } else if (base64.startsWith('UklGR')) {
        prefix += 'webp';
      } else {
        prefix += 'png'; // افتراضي
      }

      return `${prefix};base64,${base64}`;
    }
    return '';
  }


  ngAfterViewInit() {
    // تأخير بسيط للتأكد أن DOM تم تحميله
    setTimeout(() => {
      this.route.fragment.subscribe(fragment => {
        if (fragment) {
          const element = document.getElementById(fragment);
          if (element) {
            element.scrollIntoView({ behavior: 'smooth' });
          }
        }
      });
    }, 50);
  }


// الميثود:
getFeaturedServices(): void {
  this.isLoadingServices = true;
  this.http.get<any[]>('https://meryamtest-001-site1.etempurl.com/api/services/featured')
    .subscribe({
      next: (res) => {
        this.isLoadingServices = false;
        this.featuredServices = res ?? [];
      },
      error: () => {
        this.isLoadingServices = false;
        this.toastr.error('Failed to load featured services.');
      }
    });
}

/** تحويل رقم التقييم إلى نجوم */
getStars(rating: number): string {
  const full = Math.round(rating);
  const empty = 5 - full;
  return '★'.repeat(full) + '☆'.repeat(empty);
}

/** لون الكارت حسب الكاتيغوري */
getCategoryClass(category: string): string {
  const map: Record<string, string> = {
    'Tech & IT': 'fs-card__top--teal',
    'Tutoring': 'fs-card__top--blue',
    'Home Repair': 'fs-card__top--amber',
    'Cleaning': 'fs-card__top--green',
    'Design': 'fs-card__top--purple',
  };
  return map[category] ?? 'fs-card__top--teal';
}

}
