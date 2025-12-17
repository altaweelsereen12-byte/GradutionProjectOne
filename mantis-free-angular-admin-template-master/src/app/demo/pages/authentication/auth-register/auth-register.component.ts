// Angular import
import { Component, OnInit, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterModule } from '@angular/router';
import { RegistrationModel } from '../../../../model-view/registeration-model';
import { RegisterService } from '../../../../service/register-service';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-auth-register',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, NzSpinModule],
  templateUrl: './auth-register.component.html',
  styleUrl: './auth-register.component.scss',
  providers:[RegisterService]
})
export class AuthRegisterComponent implements OnInit {
  private registerService = inject(RegisterService); 
  private router = inject(Router);
  isLoadingSearch = false;
  toastr = inject(ToastrService);
  constructor() { }

  ngOnInit() {
    console.log('✅ Login تم تحميله!');
      //The component has finished loading(like calling APIs or setting data)
  }

  input: RegistrationModel = new RegistrationModel();// object 

  creatAccount() {
    this.isLoadingSearch = true;

    //بتشيكي اذا كان الكونفيرم باسورد == بساسورد
    if (this.input.passwordHash != this.input.confirmPassword) {
      this.toastr.error("❌ Password not match")
      this.isLoadingSearch = false;

      return;

    }
    this.isLoadingSearch = true;

    this.registerService.register(this.input).subscribe({
      next: (res) => {
        if (res != null && res.success) {

          this.isLoadingSearch = false;
          this.toastr.success("✅ Registration successful")
          this.router.navigate(['/login']);

          console.log('✅ Registration successful', res);
        } else {
          this.isLoadingSearch = false;

          this.toastr.error(res.message)
        }
      },
      error: (err) => {
        this.isLoadingSearch = false

        console.error('❌ Registration failed', err)
      }
    }); 
  }//subscribe:Watch(track it) this action and tell me when it finishes —
  //whether it succeeded or failed

  // public method
  SignUpOptions = [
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
