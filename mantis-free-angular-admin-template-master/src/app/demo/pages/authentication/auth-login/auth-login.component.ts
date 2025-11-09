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
  constructor() { }

  loginInput: loginModel = new loginModel()//object

  ngOnInit() {
    console.log('✅ تم تحميله!');
    
  }
  createLogin() {
    this.loginservice.login(this.loginInput).subscribe({
      next: (log) => {
        console.log('✅ login successful', log);

        // 🔹 إعادة توجيه المستخدم إلى صفحة login
        this.router.navigate(['/login']);
      },
      error: (err) => console.error('❌ login failed', err)
    });


  }


  forgotpassword() {
    this.router.navigate(['/forgot-password']);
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
