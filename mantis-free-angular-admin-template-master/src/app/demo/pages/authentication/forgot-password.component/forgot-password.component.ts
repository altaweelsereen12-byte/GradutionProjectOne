import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { changepasswordModel } from '../../../../model-view/change_password_model';
import { FormsModule } from '@angular/forms';
import { LoginService } from '../../../../service/login-service';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';
@Component({
  selector: 'app-forgot-password.component',
  imports: [RouterModule, FormsModule, HttpClientModule, NzSpinModule, CommonModule],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.scss',
  providers: [LoginService]
})
export class ForgotPasswordComponent {
  resetInput: changepasswordModel = new changepasswordModel();
  private loginservice = inject(LoginService);

  isSend: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"
  isChangeTrue: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"
  isLoadingSearch = false;
  toastr = inject(ToastrService);
  constructor() { }

  verificationcode() {
    this.isLoadingSearch = true;

    this.loginservice.sendVerificationCode(this.resetInput).subscribe({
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

    this.loginservice.changePassword(this.resetInput).subscribe({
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
  






  sendResetLink() {
    console.log('Reset link for:', this.resetInput.email);
    // هنا يمكن استدعاء API لإرسال رابط إعادة تعيين كلمة المرور
  }
}
