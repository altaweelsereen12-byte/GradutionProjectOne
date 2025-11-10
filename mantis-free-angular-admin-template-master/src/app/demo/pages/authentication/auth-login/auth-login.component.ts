// project import
import { Component,inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
import { loginModel } from '../../../../model-view/login-model';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { LoginService } from '../../../../service/login-service';


@Component({

  selector: 'app-auth-login',
  imports: [RouterModule, FormsModule, HttpClientModule],
  templateUrl: './auth-login.component.html',
  styleUrl: './auth-login.component.scss',
  providers: [LoginService]

  
})
export class AuthLoginComponent {

  private loginservice = inject(LoginService);
  private router = inject(Router);
  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن

  constructor() { }

  loginInput: loginModel = new loginModel()//object

  ngOnInit() {
    console.log('✅ تم تحميله!');
    
  }
  createLogin() {
    debugger
    this.loginservice.login(this.loginInput).subscribe({
      next: (res) => {
        debugger
        if (res!=null && res.token) {
          localStorage.setItem(this.tokenKey, res.token); // حفظ التوكن بعد تسجيل الدخول

          this.router.navigate(['/dashboard']); // change to your route
        }
      },
        error: (err) => console.error('❌ login failed', err)
      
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
