import { CommonModule } from '@angular/common';

import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { MainProductsFilterModel, MainProductsModel } from '../../../model-view/Main_products_model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { MainProductsService } from '../../../service/main-products.service';
import { ToastrService } from 'ngx-toastr';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NzIconModule } from 'ng-zorro-antd/icon';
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
  private MainProductsService = inject(MainProductsService);
  private modalService = inject(NgbModal);
  MainProductsFilterInput: MainProductsFilterModel = new MainProductsFilterModel();
  mainProductInput: MainProductsModel = new MainProductsModel();
  mainProductList: MainProductsModel[] = [];
  currnteProduct: number;
  toastr = inject(ToastrService);
  deletingMap: any;
  showLoader: boolean = false;
  ngOnInit() {
    console.log('✅ تم تحميله!');
    this.getMainProductsList()
  }

  isLoadingSearch = false;

  getMainProductsList() {
    this.isLoadingSearch = true;

    this.MainProductsService.mainProducts(this.MainProductsFilterInput).subscribe({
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
      this.currnteProduct = mainproduct.id;
      this.isLoadingSearch = false;

      this.mainProductInput = structuredClone(mainproduct);
    } else {
      this.mainProductInput = new MainProductsModel();
    }
    this.modalService.open(content);
  }

  save() {
    this.isLoadingSearch = true;

    if (!this.currnteProduct) {
      this.MainProductsService.mainProductCreate(this.mainProductInput).subscribe({

        next: (res) => {
          if (res && res.success) {
            this.modalService.dismissAll()
            this.getMainProductsList()
            this.isLoadingSearch = false;

            this.toastr.success('Product created ✔️')
          } else {
            this.isLoadingSearch = false;

            this.toastr.success(res.message)

          }
        },
        error: () => {
          this.toastr.error('Failed to create ❌')
          this.isLoadingSearch = false;

        },
      });

    } else {
      this.MainProductsService.mainProductEdit(this.mainProductInput).subscribe({
        next: (res) => {
          if (res && res.success) {
            this.modalService.dismissAll()
            this.getMainProductsList()
            this.toastr.success('Product updated ✔️')
            this.isLoadingSearch = false;

          } else {

            this.toastr.error(res.message)
            this.isLoadingSearch = false;

          }
        },
        error: () => {
          this.toastr.error('Failed to update ❌')
          this.isLoadingSearch = false;

        },
      });
    }


    




  }

 

  deleteMainProduct(id: number) {
    // استبدال confirm العادي بـ SweetAlert2
    Swal.fire({
      title: 'Are you sure?',
      text: "You won't be able to revert this!",
      icon: 'warning',
      showCancelButton: true,
      confirmButtonColor: '#3085d6',
      cancelButtonColor: '#d33',
      confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
      if (!result.isConfirmed) return; // إذا ضغط Cancel نخرج

      else {
        // تفعيل Loader فقط للمنتج الجاري حذفه
        this.deletingMap = this.deletingMap || [];
        this.deletingMap[id] = true;
        this.showLoader = true;

        this.MainProductsService.deleteMainProduct(id).subscribe({
          next: (res) => {
            this.showLoader = true;

            if (res && res.success) {
              this.showLoader = false;
              // إعادة تحميل القائمة بعد الحذف
              this.getMainProductsList();
              Swal.fire('Deleted!', 'Product has been deleted.', 'success');
            } else {
              Swal.fire('Error!', res.message || 'Failed to delete ❌', 'error');
            }

            this.showLoader = false;
            // إيقاف Spinner بعد انتهاء العملية
            this.deletingMap[id] = false;
          },
          error: () => {
            this.showLoader = false;
            Swal.fire('Error!', 'Failed to delete ❌', 'error');
            this.deletingMap[id] = false;
          }
        });
      }
    });


  }
}

