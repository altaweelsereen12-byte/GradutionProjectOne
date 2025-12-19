// project import
import { Component,inject } from '@angular/core';
import { Router, RouterModule } from '@angular/router';
//import { loginModel } from '../../../../model-view/login-model';
import { HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { loginModel } from 'src/app/model-view/login-model';
import { UserLoginService } from 'src/app/service/user-login-service';
//import { UserLoginService } from '../../../../service/user-login-service';


@Component({

  selector: 'app-auth-login',
   standalone: true,  // ✅ ضروري
  imports: [RouterModule, FormsModule, HttpClientModule],
  templateUrl: './user-login.component.html',
  styleUrls:['./user-login.component.scss'] ,
  providers: [UserLoginService]

  
})
export class UserLoginComponent {

  private loginservice = inject(UserLoginService);
  private router = inject(Router);
  private tokenKey = 'userToken'; // مفتاح تخزين التوكن

  constructor() { }

  loginInput: loginModel = new loginModel();//object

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

          this.router.navigate(['/user-dashboard']); // change to your route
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
