// project import
import { Component,inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { loginModel } from '../../../../model-view/login-model';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { LoginService } from '../../../../service/login-service';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';


@Component({

  selector: 'app-auth-login',
  imports: [RouterModule, FormsModule, CommonModule, HttpClientModule, NzSpinModule],
  templateUrl: './auth-login.component.html',
  styleUrl: './auth-login.component.scss',
  providers: [LoginService]

  
})
export class AuthLoginComponent {

  private loginservice = inject(LoginService);
  private router = inject(Router);
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن
  isLoadingSearch = false;
  toastr = inject(ToastrService);

  constructor() { }

  loginInput: loginModel = new loginModel()//object

  ngOnInit() {
    console.log('✅ تم تحميله!');
    
  }
  createLogin() {
    this.isLoadingSearch = true;

    this.loginservice.login(this.loginInput).subscribe({
      next: (res) => {
        this.isLoadingSearch = false;

        if (res != null && res.success && res.token) {
          localStorage.setItem(this.tokenKey, res.token); // حفظ التوكن بعد تسجيل الدخول

          this.router.navigate(['/dashboard']); // change to your route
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
    this.router.navigate(['/forgot-password']);
  }


  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }
  logout() {
    localStorage.removeItem(this.tokenKey);
  }


  // public method
  SignInOptions = [
    {
      image: 'assets/images/authentication/google.svg',
      name: 'Google'
    },
    {
      image: 'assets/images/authentication/twitter.svg',
      name: 'Twitter'
    },
    {
      image: 'assets/images/authentication/facebook.svg',
      name: 'Facebook'
    }
  ];
}
