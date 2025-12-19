// Angular import
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
//import { RegistrationModel } from '../../../../model-view/registeration-model';
//import { RegisterService } from '../../../../service/register-service';
import { RegistrationModel } from 'src/app/model-view/registeration-model';
import { RegisterService } from 'src/app/service/register-service';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-auth-register',
  standalone: true,  // ✅
  imports: [RouterModule, FormsModule, HttpClientModule],
  templateUrl: './user-register.component.html',
  styleUrls: ['./user-register.component.scss'],
  providers:[RegisterService]
})
export class AuthRegisterComponent implements OnInit {
  private registerService = inject(RegisterService); 
  private router = inject(Router);

  input: RegistrationModel = new RegistrationModel();// object 

// public method
   SignUpOptions = [
    { image: 'assets/images/authentication/google.svg', name: 'Google' },
    { image: 'assets/images/authentication/twitter.svg', name: 'Twitter' },
    { image: 'assets/images/authentication/facebook.svg', name: 'Facebook' }
  ];

  constructor() { }

  ngOnInit() {
    console.log('✅ Login تم تحميله!');
      //The component has finished loading(like calling APIs or setting data)
  }


  creatAccount() {
    //بتشيكي اذا كان الكونفيرم باسورد == بساسورد
    if (this.input.passwordHash != this.input.confirmPassword) {
    //add notification
    return;

    //}
    this.registerService.register(this.input).subscribe({
      next: (res) => {
        console.log('✅ Registration successful', res);

        // 🔹 إعادة توجيه المستخدم إلى صفحة login
this.router.navigate(['/user-login']);
      },
      error: (err) => console.error('❌ Registration failed', err)
    });
  }//subscribe:Watch(track it) this action and tell me when it finishes —
  //whether it succeeded or failed

  
}
}