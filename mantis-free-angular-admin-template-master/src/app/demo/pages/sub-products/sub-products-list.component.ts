import { Component, OnInit, inject } from '@angular/core';
import { SubProductService } from '../../../service/sub-product.service';
import { SubProductModel } from '../../../model-view/product_model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { ToastrService } from 'ngx-toastr';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import Swal from 'sweetalert2';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { HttpClientModule } from '@angular/common/http';
import { MainProductsService } from '../../../service/main-products.service';

@Component({
  selector: 'app-sub-products-list',
  templateUrl: './sub-products-list.component.html',
  styleUrls: ['./sub-products-list.component.scss'],
  imports: [RouterModule, FormsModule, HttpClientModule,
    CommonModule, CardComponent,
    NzSpinModule, NzIconModule],
})
export class SubProductsListComponent implements OnInit {
  subProducts: any[] = [];
  mainproducts: any[] = [];
  subProductInput: SubProductModel = new SubProductModel()
  currnteProduct: number;
  // حالياً ثابتين المين برودكت رقم 1 (مو مؤقتاً)
  selectedMainProductId: number = null;
  private subProductService = inject(MainProductsService);
  isLoadingSearch = false;
  private modalService = inject(NgbModal);
  toastr = inject(ToastrService);
  deletingMap: any;
  showLoader: boolean = false;
  constructor() { }

  ngOnInit(): void {
    this.loadData();
    this.loadMainProduct();
  }

  loadData(): void {
    this.subProductService.getAll().subscribe({
      next: (data) => {
        this.subProducts = data;
        console.log('Sub products: ', data);
      },
      error: (err) => {
        console.error('Error loading sub products', err);
      }
    });
  }

  loadMainProduct(): void {
    this.isLoadingSearch = true;

    this.subProductService.getAllMainProduct().subscribe({
      next: (data) => {
        this.isLoadingSearch = false;

        this.mainproducts = data;
      },
      error: (err) => {
        this.isLoadingSearch = false;

        console.error('Error loading sub products', err);
      }
    });
  }




  open(content: any, subproduct: SubProductModel = null) {
    if (subproduct) {
      this.currnteProduct = subproduct.id;
      this.isLoadingSearch = false;

      this.subProductInput = structuredClone(subproduct);
    } else {
      this.subProductInput = new SubProductModel();
    }
    this.modalService.open(content);
  }

  save() {
    this.isLoadingSearch = true;

    if (!this.currnteProduct) {
      this.subProductService.add(this.subProductInput).subscribe({

        next: (res) => {
          if (res && res.success) {
            this.modalService.dismissAll()
            this.loadData()
            this.isLoadingSearch = false;

            this.toastr.success('Product created ✔️')
          } else {
            this.isLoadingSearch = false;

            this.toastr.error(res.message)

          }
        },
        error: () => {
          this.toastr.error('Failed to create ❌')
          this.isLoadingSearch = false;

        },
      });

    } else {
      this.subProductService.edit(this.subProductInput).subscribe({
        next: (res) => {
          if (res && res.success) {
            this.modalService.dismissAll()
            this.loadData()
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

  deleteSubProduct(id: number) {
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

        this.subProductService.delete(id).subscribe({
          next: (res) => {
            this.showLoader = true;

            if (res && res.success) {
              this.showLoader = false;
              // إعادة تحميل القائمة بعد الحذف
              this.loadData();
              Swal.fire('Deleted!', 'Product has been deleted.', 'success');
            } else {
              Swal.fire('Error!', res.message || 'Failed to delete ❌', 'error');
            }

            this.showLoader = false;
            // إيقاف Spinner بعد انتهاء العملية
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
