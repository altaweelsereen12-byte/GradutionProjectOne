import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { MainProductsService } from '../../../service/main-products.service';
import { MainProductsFilterModel, MainProductsModel } from '../../../model-view/Main_products_model';
import { NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
/*import { Component,ChangeDetectorRef } from '@angular/core';*/
import Swal from 'sweetalert2';

@Component({
  selector: 'app-main-products.component',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, CardComponent],
  templateUrl: './main-products.component.html',
  styleUrl: './main-products.component.scss'
})
export class MainProductsComponent {
  private MainProductsService = inject(MainProductsService);
  private modalService = inject(NgbModal);
  private router = inject(Router);
  
  MainProductsFilterInput: MainProductsFilterModel = new MainProductsFilterModel();
  mainProductInput: MainProductsModel = new MainProductsModel();
  mainProductList: MainProductsModel[] = [];
  currentProductId: number = 0;
  currentModalRef: NgbModalRef | null = null;
  isLoading: boolean = false;
  
  ngOnInit() {
    console.log('✅ تم تحميل صفحة المنتجات الرئيسية');
    this.getMainProductsList();
  }

  getMainProductsList() {
    this.isLoading = true;
    this.MainProductsService.mainProducts(this.MainProductsFilterInput).subscribe({
      next: (res) => {        
        if (res) {
          this.mainProductList = res;
          this.isLoading = false;
        }
      },
      error: (err) => {
        console.error('❌ فشل في تحميل المنتجات', err);
        this.isLoading = false;
        this.showErrorAlert('فشل في تحميل المنتجات');
      }
    });
  }

  open(content: any, mainproduct: MainProductsModel | null = null) {
    if (mainproduct) {
      this.currentProductId = mainproduct.id;
      this.mainProductInput = structuredClone(mainproduct);
    } else {
      this.currentProductId = 0;
      this.mainProductInput = new MainProductsModel();
    }
    this.currentModalRef = this.modalService.open(content, { 
      size: 'lg',
      backdrop: 'static',
      keyboard: false
    });
  }

  save() {
    if (!this.mainProductInput.name || this.mainProductInput.name.trim() === '') {
      this.showErrorAlert('يرجى إدخال اسم المنتج');
      return;
    }

    if (this.currentProductId === 0) {
      // إنشاء منتج جديد
      this.MainProductsService.mainProductCreate(this.mainProductInput).subscribe({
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
      this.MainProductsService.mainProductEdit(this.mainProductInput).subscribe({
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
    this.MainProductsService.mainProductDelete(productId).subscribe({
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