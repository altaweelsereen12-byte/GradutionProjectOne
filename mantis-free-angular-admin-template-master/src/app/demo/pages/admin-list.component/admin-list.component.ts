import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import Swal from 'sweetalert2';
import { AdminService } from '../../../service/admin.service';
import { AdminDto } from '../../../model-view/admin.model';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-admin-list.component',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, CardComponent,
    NzSpinModule],
  templateUrl: './admin-list.component.html',
  styleUrls: ['./admin-list.component.scss']
})
export class AdminListComponent {
  private adminService = inject(AdminService);
  private modalService = inject(NgbModal);
  private router = inject(Router);
  toastr = inject(ToastrService);

  adminList: AdminDto[] = [];
  currentAdminInput: AdminDto = new AdminDto();
currentAdminId: number | null = null;
  currentModalRef: NgbModalRef | null = null;
  isLoading: boolean = false;
  isLoadingSearch: boolean = false;

  ngOnInit() {
    console.log('✅ The admin menu page has been loaded.');
    this.getAdminList();
  }

  getAdminList() {
    this.isLoading = true;
    this.adminService.getAdmins().subscribe({
      next: (res) => {
        this.adminList = res;
        this.isLoading = false;
      },
      error: (err) => {
        console.error('❌ Admin loading failed', err);
        this.isLoading = false;
        this.showErrorAlert('Admin loading failed');
      }
    });
  }

  open(content: any, admin: AdminDto | null = null) {
    if (admin) {
this.currentAdminId = admin.id || null;
      this.currentAdminInput = structuredClone(admin);
    } else {
      this.currentAdminId = null;
      this.currentAdminInput = new AdminDto();
    }
    this.currentModalRef = this.modalService.open(content, {
      size: 'lg',
      backdrop: 'static',
      keyboard: false
    });
  }

  save() {
    if (!this.currentAdminInput.username || this.currentAdminInput.username.trim() === '') {
      this.showErrorAlert('Please enter your username');
      return;
    }

    if (!this.currentAdminId) {
      // إنشاء إدمن جديد
      this.isLoadingSearch = true;

      this.adminService.createAdmin(this.currentAdminInput).subscribe({
        next: (res:any) => {
          this.isLoadingSearch = false;
          if (res != null && res.success) {
            this.toastr.success("Created successfully");
            this.closeModal();
            this.getAdminList();
          } else {
            this.toastr.error(res.message);
 }
        },
        error: (err) => {
          this.isLoadingSearch = false;

          console.error('❌ Failed to add admin', err);
          this.toastr.error("Created successfully");
        }
      });
    } else {
      // تعديل إدمن موجود
      this.adminService.updateAdmin(this.currentAdminId, this.currentAdminInput).subscribe({
        next: () => {
          this.isLoadingSearch = false;

          this.toastr.success("updated successfully");
          this.closeModal();
          this.getAdminList();
        },
        error: (err) => {
          this.isLoadingSearch = false;

          console.error('❌ Failed to edit the admin', err);
          this.showErrorAlert('Failed to edit the admin');
        }
      });
    }
  }

  viewAdmin(admin: AdminDto) {
    Swal.fire({
      title: admin.username,
      html: `
        <div class="text-start">
          <p><strong>Email:</strong> ${admin.email || '-'}</p>
          <p><strong>Mobile:</strong> ${admin.mobileNumber || '-'}</p>
          <p><strong>Address:</strong> ${admin.address || '-'}</p>
        </div>
      `,
      icon: 'info',
      confirmButtonText: 'Ok',
      customClass: {
        confirmButton: 'btn btn-primary'
      }
    });
  }

  confirmDelete(admin: AdminDto) {
    Swal.fire({
      title: 'Are you sure ?',
      text: `Admin  "${admin.username}" will be deleted`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: 'yes, delete',
      cancelButtonText: 'cancel'
    }).then((result) => {
   
      if (result.isConfirmed && admin.id != null) {
        this.deleteAdmin(admin.id);
      }
    });
  }

  deleteAdmin(adminId: number) {
    this.isLoadingSearch = true;

    this.adminService.deleteAdmin(adminId).subscribe({
      next: () => {
        this.isLoadingSearch = false;

        this.toastr.success("deleted successfully");
        this.getAdminList();
      },
      error: (err) => {
        this.isLoadingSearch = false;

        this.toastr.error("deleted failed");

      }
    });
  }

  closeModal() {
    if (this.currentModalRef) {
      this.currentModalRef.close();
      this.currentModalRef = null;
    }
    this.modalService.dismissAll()
  }

  private showSuccessAlert(message: string) {
    Swal.fire({
      title: 'Success!',
      text: message,
      icon: 'success',
      confirmButtonText: 'Ok',
      customClass: {
        confirmButton: 'btn btn-success'
      }
    });
  }

  private showErrorAlert(message: string) {
    Swal.fire({
      title: 'Error!',
      text: message,
      icon: 'error',
      confirmButtonText: 'Ok',
      customClass: {
        confirmButton: 'btn btn-danger'
      }
    });           
  }
}
