import { Component, inject } from '@angular/core';
import { OrderItemModel, OrderModel } from '../../../model-view/order_model';
import { OrderService } from '../../../service/order-service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { HttpClientModule } from '@angular/common/http';
import Swal from 'sweetalert2';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-order.component',
  imports: [RouterModule, FormsModule, HttpClientModule,
    CommonModule, CardComponent,
    NzSpinModule, NzIconModule], templateUrl: './order.component.html',
  styleUrl: './order.component.scss'
})
export class OrderComponent {
  private orderService = inject(OrderService);
  Math = Math; // ⚠️ أضف هذا السطر
  toastr = inject(ToastrService);

  orders: OrderModel[] = [];
  selectedOrderItems: OrderItemModel[] = [];
  showItemsModal = false;
  page = 1;
  pageSize = 10;
  totalCount = 0;
  isLoadingSearch = false;


  ngOnInit(): void {
    this.loadOrders();
  }
  // لإظهار Modal الفاتورة
  showInvoiceModal = false;
  selectedOrderForInvoice: any = null;

  openInvoiceModal(order: any) {
    this.selectedOrderForInvoice = order;
    this.isLoadingSearch = true;

    this.orderService.getOrderItems(order.id)
      .subscribe(items => {
        this.isLoadingSearch = false;

        this.selectedOrderItems = items;
      });
    this.showInvoiceModal = true;
  }

  closeInvoiceModal() {
    this.selectedOrderForInvoice = null;
    this.showInvoiceModal = false;
  }

  loadOrders() {
    this.isLoadingSearch = true;

    this.orderService.getPagedOrders(this.page, this.pageSize)
      .subscribe(res => {
        this.isLoadingSearch = false;

        this.orders = res.orders;
        this.totalCount = res.totalCount;
      });
  }

  openItemsModal(orderId: number) {
    this.isLoadingSearch = true;

    this.orderService.getOrderItems(orderId)
      .subscribe(items => {
        this.isLoadingSearch = false;

        this.selectedOrderItems = items;
        this.showItemsModal = true;
      });
  }

  closeItemsModal() {
    this.showItemsModal = false;
    this.selectedOrderItems = [];
  }

  changeStatus(orderId: number, status: number) {
    if (status === 5) { // Cancelled
      Swal.fire({
        title: 'Cancel Order',
        input: 'text',
        inputLabel: 'Reason for cancellation',
        inputPlaceholder: 'Enter reason here...',
        showCancelButton: true,
        confirmButtonText: 'Submit',
        cancelButtonText: 'Cancel',
        inputValidator: (value) => {
          return value ? undefined : 'You must enter a reason!';
        }
      }).then((result) => {
        if (result.isConfirmed) {
          const cancelReason = result.value;

          this.isLoadingSearch = true;

          this.orderService.updateOrderStatus(orderId, status, cancelReason).subscribe(() => {
            this.isLoadingSearch = false;

            this.toastr.success('Updated successfully ✔️')
            this.loadOrders();
          }, err => {
            this.isLoadingSearch = false;

            this.toastr.success('Error Updating Status', err.error?.message);
          });
        }
      });
    } else {
      Swal.fire({
        title: 'Are you sure?',
        text: "You , Want To Update Order Satus !",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Yes, Im Sure!'
      }).then((result) => {
        this.isLoadingSearch = true;

        // الحالات الأخرى
        this.orderService.updateOrderStatus(orderId, status).subscribe(() => {
          this.isLoadingSearch = false;

          this.toastr.success('Updated successfully ✔️')
          this.loadOrders();
        }, err => {
          this.isLoadingSearch = false;

          this.toastr.success('Error Updating Status', err.error?.message);
        });
      }
      )}
  }

  getStatusText(status: number): string {
    switch (status) {
      case 1: return 'Pending';
      case 2: return 'Processing';
      case 3: return 'Shipped';
      case 4: return 'Delivered';
      case 5: return 'Cancelled';
      case 6: return 'Delivered Waiting Service Done';
      default: return 'Unknown';
    }
  }

  onPageChange(newPage: number) {
    this.page = newPage;
    this.loadOrders();
  }
}


