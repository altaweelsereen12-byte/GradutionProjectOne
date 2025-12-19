import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { MainProductsFilterModel, MainProductsModel } from '../../../model-view/Main_products_model';
/*HEAD
/*import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
/*import { Component,ChangeDetectorRef } from '@angular/core';*/
import { NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { MainProductsService } from '../../../service/main-products.service';
import { ToastrService } from 'ngx-toastr';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzIconModule } from 'ng-zorro-antd/icon';
//>>>>>>> 2f728cdeaa9723b8d2fdfd4f878401a88366b40c
import Swal from 'sweetalert2';

@Component({
  selector: 'app-main-products.component',
  imports: [RouterModule, FormsModule, HttpClientModule,
    CommonModule, CardComponent,
    NzSpinModule, NzIconModule],
  templateUrl: './main-products.component.html',
  styleUrl: './main-products.component.scss',
})
export class MainProductsComponent {
  private mainProductsService = inject(MainProductsService);
  private modalService = inject(NgbModal);
  MainProductsFilterInput: MainProductsFilterModel = new MainProductsFilterModel();
  mainProductInput: MainProductsModel = new MainProductsModel();
  mainProductList: MainProductsModel[] = [];
  currentProductId: number;
  toastr = inject(ToastrService);
  deletingMap: any;
  showLoader: boolean = false;
  currentModalRef: NgbModalRef | null = null;
  ngOnInit() {
    console.log('✅ تم تحميل صفحة المنتجات الرئيسية');
    this.getMainProductsList();
  }

  isLoadingSearch = false;

  getMainProductsList() {
    this.isLoadingSearch = true;

    this.mainProductsService.mainProducts(this.MainProductsFilterInput).subscribe({
      next: (res) => {
        this.mainProductList = res;
        this.isLoadingSearch = false;
      },
      error: (err) => {
        console.error('❌ failed', err);
        this.isLoadingSearch = false;
      }
    });
  }



  open(content: any, mainproduct: MainProductsModel = null) {
    if (mainproduct) {
      this.currentProductId = mainproduct.id;
      this.isLoadingSearch = false;

      this.mainProductInput = structuredClone(mainproduct);
    } else {
      this.mainProductInput = new MainProductsModel();
    }
    this.modalService.open(content);
  }

  

 

  

  save() {
    if (!this.mainProductInput.name || this.mainProductInput.name.trim() === '') {
      this.showErrorAlert('يرجى إدخال اسم المنتج');
      return;
    }


    if (this.currentProductId === 0) {
      // إنشاء منتج جديد
      this.mainProductsService.mainProductCreate(this.mainProductInput).subscribe({
        next: (res) => {
          this.showSuccessAlert('تم إضافة المنتج بنجاح');
          this.closeModal();
          this.getMainProductsList();
        },
        error: (err) => {
          console.error('❌ فشل في إضافة المنتج', err);
          this.showErrorAlert('فشل في إضافة المنتج');
        }
      });
    } else {
      // تعديل منتج موجود
      this.mainProductsService.mainProductEdit(this.mainProductInput).subscribe({
        next: (res) => {
          this.showSuccessAlert('تم تعديل المنتج بنجاح');
          this.closeModal();
          this.getMainProductsList();
        },
        error: (err) => {
          console.error('❌ فشل في تعديل المنتج', err);
          this.showErrorAlert('فشل في تعديل المنتج');
        }
      });
    }
  }

  viewProduct(product: MainProductsModel) {
    Swal.fire({
      title: product.name,
      html: `
        <div class="text-start">
          <p><strong>الوصف:</strong></p>
          <p>${product.description || 'لا يوجد وصف'}</p>
          <hr>
          <p><strong>معرف المنتج:</strong> ${product.id}</p>
        </div>
      `,
      icon: 'info',
      confirmButtonText: 'موافق',
      customClass: {
        confirmButton: 'btn btn-primary'
      }
    });
  }

  confirmDelete(product: MainProductsModel) {
    Swal.fire({
      title: 'هل أنت متأكد؟',
      text: `ستقوم بحذف المنتج "${product.name}" نهائياً`,
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#d33',
      cancelButtonColor: '#3085d6',
      confirmButtonText: 'نعم، احذفه',
      cancelButtonText: 'إلغاء'
    }).then((result) => {
      if (result.isConfirmed) {
        this.deleteProduct(product.id);
      }
    });
  }

  deleteProduct(productId: number) {
    this.mainProductsService.deleteMainProduct(productId).subscribe({
      next: (res) => {
        this.showSuccessAlert('تم حذف المنتج بنجاح');
        this.getMainProductsList();
      },
      error: (err) => {
        console.error('❌ فشل في حذف المنتج', err);
        this.showErrorAlert('فشل في حذف المنتج');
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
      title: 'نجاح!',
      text: message,
      icon: 'success',
      confirmButtonText: 'موافق',
      customClass: {
        confirmButton: 'btn btn-success'
      }
    });
  }

  private showErrorAlert(message: string) {
    Swal.fire({
      title: 'خطأ!',
      text: message,
      icon: 'error',
      confirmButtonText: 'موافق',
      customClass: {
        confirmButton: 'btn btn-danger'
      }
    });
  }
}
