import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import Swal from 'sweetalert2';
import { LoginService } from '../../../service/login-service';
import { AdminDto } from '../../../model-view/admin.model';
import { AdminService } from '../../../service/admin.service';   // ⭐ تمت الإضافة
import { NzSpinModule } from 'ng-zorro-antd/spin';

@Component({            
  selector: 'app-admin-profile',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, CardComponent, NzSpinModule],
  templateUrl: './admin-profile.component.html',
  styleUrls: ['./admin-profile.component.scss']
})
export class AdminProfileComponent {

  private loginService = inject(LoginService);
  private adminService = inject(AdminService);    // ⭐ تمت الإضافة
  private modalService = inject(NgbModal);
  private router = inject(Router);

  currentAdminInput: AdminDto = new AdminDto();
  currentModalRef: NgbModalRef | null = null;
  isLoading: boolean = false;

  ngOnInit() {
    console.log('📌 Admin Profile Loaded');
    this.loadAdminProfile();
  }
  isLoadingSearch = false;

  loadAdminProfile() {

    this.isLoading = true;
    const user = this.loginService.getLoggedInUser();

    /*if (!user) {
      this.showErrorAlert('يجب تسجيل الدخول أولاً');
      this.router.navigate(['/user-login']);
      return;
    }*/
    const adminId = Number(user.sub); // رقم الإدمن من JWT
    this.isLoadingSearch = true;

    // ⭐ تعبئة القيم بناءً على UserToken
    this.adminService.getAdminById(adminId).subscribe({
      next: (res) => {
        this.isLoadingSearch = false;

      this.currentAdminInput = res; // تعبئة النموذج بالبيانات
      this.isLoading = false;
    },
      error: () => {
        this.isLoadingSearch = false;

      this.showErrorAlert('faild, please try again later');
      this.isLoading = false;
    }
  });

    this.isLoading = false;
  }

  open(content: any) {
    this.currentModalRef = this.modalService.open(content, {
      size: 'lg',
      backdrop: 'static',
      keyboard: false
    });
  }

  save() {

    const user = this.loginService.getLoggedInUser();
    if (!user) return;

    const adminId = Number(user.sub);   // ⭐ رقم الإدمن من JWT

    this.isLoading = true;

    // 🔥 **استدعاء API**
    this.adminService.updateAdmin(adminId, this.currentAdminInput).subscribe({
      next: () => {
        this.showSuccessAlert('The data have been updated sucessfully');
        this.closeModal();
        this.isLoading = false;
      },
      error: () => {
        this.showErrorAlert('faild, please try again later');
        this.isLoading = false;
      }
    });
  }

  closeModal() {
    if (this.currentModalRef) {
      this.currentModalRef.close();
      this.currentModalRef = null;
    }
  }

  private showSuccessAlert(message: string) {
    Swal.fire({
      title: 'success!',
      text: message,
      icon: 'success',
      confirmButtonText: 'confirm'
    });
  }

  private showErrorAlert(message: string) {
    Swal.fire({
      title: 'Fail!',
      text: message,
      icon: 'error',
      confirmButtonText: 'confirm'
    });
  }
}
