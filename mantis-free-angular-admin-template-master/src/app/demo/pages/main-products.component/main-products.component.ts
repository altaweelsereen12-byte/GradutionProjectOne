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
  imagePreviews: string;

  ngOnInit() {
    console.log('✅ تم تحميل صفحة المنتجات الرئيسية');
    this.getMainProductsList();
  }

  isLoadingSearch = false;


  onImagesSelected(event: any) {
    const files = event.target.files;
    for (let i = 0; i < files.length; i++) {
      const file = files[i];

      const reader = new FileReader();
      reader.onload = (e: any) => {
        const base64 = e.target.result as string;
        this.mainProductInput.image = file;
        // حفظ للعرض
        this.imagePreviews=base64;

        // حفظ بالمنتج كـ Base64

      };
      reader.readAsDataURL(file);
    }
  }


  removeImage(img: string) {
    const index = this.imagePreviews.indexOf(img);
    if (index >= 0) {
      this.imagePreviews=null;
      this.mainProductInput.image = null;;
    }
  }

  getImageUrl(base64: string): string {
    if (!base64) return '';

    // إذا السلسلة تبدأ بـ "data:image/"، نرجعها كما هي
    if (base64.startsWith('data:image/')) {
      return base64;
    }

    // نحدد النوع بناءً على البادئة الخاصة بالـ base64
    let prefix = 'data:image/';
    if (base64.startsWith('iVBORw0KGgo')) {
      prefix += 'png';
    } else if (base64.startsWith('/9j/')) {
      prefix += 'jpeg';
    } else if (base64.startsWith('UklGR')) {
      prefix += 'webp';
    } else {
      prefix += 'png'; // افتراضي
    }

    return `${prefix};base64,${base64}`;
  }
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
    if (mainproduct && mainproduct.id) {
      this.currentProductId = mainproduct.id;
      this.isLoadingSearch = false;
      this.imagePreviews = mainproduct.imageUrl;
      this.mainProductInput = structuredClone(mainproduct);
    } else {
      this.mainProductInput = new MainProductsModel();
    }
    this.modalService.open(content);
  }

  

 

  

  save() {
    if (!this.mainProductInput.name || this.mainProductInput.name.trim() === '') {
      this.showErrorAlert('please fill name');
      return;
    }
    const formData = new FormData();

    // الحقول العادية
    formData.append('name', this.mainProductInput.name || '');
    formData.append('description', this.mainProductInput.description || '');
    formData.append('image', this.mainProductInput.image);
    if (this.currentProductId)
      formData.append('id', this.currentProductId.toString());


    if (this.currentProductId == null) {
      this.isLoadingSearch = true
      // إنشاء منتج جديد
      this.mainProductsService.mainProductCreate(formData).subscribe({
        next: (res) => {
          this.isLoadingSearch = false

          this.toastr.success('added successfully');
          this.closeModal();
          this.getMainProductsList();
        },
        error: (err) => {
          this.isLoadingSearch = false

          console.error('❌ فشل في إضافة المنتج', err);
          this.toastr.error('failed to create main product');
        }
      });
    } else {
      // تعديل منتج موجود
      this.isLoadingSearch = true

      this.mainProductsService.mainProductEdit(formData).subscribe({
        next: (res) => {
          this.isLoadingSearch = false

          this.toastr.success('update successfully');
          this.closeModal();
          this.getMainProductsList();
        },
        error: (err) => {
          this.isLoadingSearch = false

          console.error('❌ failed', err);
          this.toastr.error('failed to create main product');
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
    this.isLoadingSearch = true

    this.mainProductsService.deleteMainProduct(productId).subscribe({
      next: (res) => {
        this.isLoadingSearch = false

        this.toastr.success('deleted successfully');
        this.getMainProductsList();
      },
      error: (err) => {
        this.isLoadingSearch = false

        console.error('deleted failed', err);
        this.toastr.error('deleted failed');
      }
    });
  }

  closeModal() {
    this.modalService.dismissAll();
    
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
