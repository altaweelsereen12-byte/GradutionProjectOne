import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { changepasswordModel } from '../../../../model-view/change_password_model';
import { FormsModule } from '@angular/forms';
import { LoginService } from '../../../../service/login-service';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
@Component({
  selector: 'app-forgot-password.component',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule],
  templateUrl: './forgot-password.component.html',
  styleUrl: './forgot-password.component.scss',
  providers: [LoginService]
})
export class ForgotPasswordComponent {
  resetInput: changepasswordModel = new changepasswordModel();
  private loginservice = inject(LoginService);

  isSend: boolean = false; // مبدئيًا false حتى يظهر زر "verification code"

  constructor() { }

  verificationcode() {
    this.loginservice.sendVerificationCode(this.resetInput).subscribe({
      next: (res) => {
        if (res) {
          this.isSend = true;
        }
      },
      error: (err) => console.error('❌ Registration failed', err)
    });
  }

  changePassword() {
    this.loginservice.changePassword(this.resetInput).subscribe({
      next: (res) => {
        if (res) {
          this.isSend = true;
        }
      },
      error: (err) => console.error('❌ Registration failed', err)
    });
  }
  






  sendResetLink() {
    console.log('Reset link for:', this.resetInput.email);
    // هنا يمكن استدعاء API لإرسال رابط إعادة تعيين كلمة المرور
  }
}
