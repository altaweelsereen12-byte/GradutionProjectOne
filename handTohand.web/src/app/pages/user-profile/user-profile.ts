import { HttpClient, HttpClientModule, HttpHeaders } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { ToastrService } from 'ngx-toastr';
import { LogedinService } from '../../services/logedin.service';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { OrderModel, OrderItemModel, PagedOrdersModel } from '../../model/order-model';
import Swal from 'sweetalert2';
import { FavoritesService } from '../../services/favorite.service';
import { ServiceOffering, CreateServiceDto, ServicesService, ServiceRequestForProvider } from '../../services/Services';

@Component({
  selector: 'app-user-profile',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  providers: [FavoritesService, ServicesService],
  templateUrl: './user-profile.html',
  styleUrl: './user-profile.scss',
  standalone: true
})
export class UserProfile {
  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  route = inject(ActivatedRoute);
  servicesService = inject(ServicesService);
  loggedInService = inject(LogedinService);
  favService = inject(FavoritesService);
  isLoadingSearch: boolean = false;
  activeTab: 'profile' | 'orders' | 'favorites' | 'services' |'service-requests' = 'profile';
  showModal = false;
  isFavLoading = false;
  Math = Math; // ⚠️ أضف هذا السطر

  orders: OrderModel[] = [];
  selectedOrderItems: OrderItemModel[] = [];
  showItemsModal = false;
  page = 1;
  pageSize = 10;
  totalCount = 0;
  user: any;

  editUser:any;
  showInvoiceModal = false;
  selectedOrderForInvoice: any = null;
  selectedOrderForOrder: any ;

  myServices: ServiceOffering[] = [];
  isServicesLoading = false;

  // فورم إضافة خدمة
  showAddServiceModal = false;
  serviceForm: CreateServiceDto = new CreateServiceDto()
  categories = ["Maintenance", "Cleaning", "Delivery", "Teaching", "Design", "Other"];
  serviceLoading = false;
  serviceSuccess = '';
  serviceError = '';

  ngOnInit(): void {
    this.loadProfile();
    this.loadOrders();
    this.loadFavorites();
  }

  loadMyServices() {
    this.isServicesLoading = true;
    this.serviceError = null;
    this.servicesService.getMyServices().subscribe({
      next: (data) => { this.myServices = data; this.isServicesLoading = false; },
      error: () => { this.isServicesLoading = false; }
    });
  }

  openAddServiceModal() {
    this.serviceForm = { title: '', description: '', category: '', price: 0, imageUrl: '' };
    this.serviceSuccess = '';
    this.serviceError = '';
    this.showAddServiceModal = true;
  }

  closeAddServiceModal() {
    this.showAddServiceModal = false;
  }
  submitService() {
    this.serviceLoading = true;
    this.servicesService.create(this.serviceForm).subscribe({
      next: () => {
        this.serviceSuccess = 'Service added successfully!';
        this.serviceLoading = false;
        this.showAddServiceModal = false;
        this.loadMyServices();
      },
      error: (err) => {
        this.serviceError = err.error?.message || 'Something went wrong';
        this.serviceLoading = false;
      }
    });
  }

  deleteService(id: number) {
    this.serviceLoading = true;

    if (!confirm('Delete this service?')) return;
    this.servicesService.delete(id).subscribe({

      next: () => {
        this.serviceLoading = false;
        this.loadMyServices()
      } ,
      error: (err) => {
        this.serviceError = err.error?.message || 'Something went wrong';
        this.serviceLoading = false;
      }
    });
  
  }
  getStatusText(status: number): string {
    switch (status) {
      case 1: return 'Pending';
      case 2: return 'Processing';
      case 3: return 'Shipped';
      case 4: return 'Delivered';
      case 5: return 'Cancelled';
      default: return 'Pending';
    }
  }
  openItemsModal(orderId: number,order:any) {
    this.isLoadingSearch = true;
    this.selectedOrderForOrder = order;
    this.http.get<OrderItemModel[]>(`https://meryamtest-001-site1.etempurl.com/api/orders/orderItems/${orderId}`)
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
  openInvoiceModal(order: any) {
    this.selectedOrderForInvoice = order;
    this.isLoadingSearch = true;

    this.http.get<OrderItemModel[]>(`https://meryamtest-001-site1.etempurl.com/api/orders/orderItems/${order.id}`)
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
  loadProfile() {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;

    this.http.get(`https://meryamtest-001-site1.etempurl.com/api/cart/userDetails`, {
      headers: headers,
    }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;

        this.user = res;
       
      },
      error: () => {
        this.toastr.error('failed to load data, try again later');
      }
    });
  }

  loadOrders() {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;

    this.http.get<PagedOrdersModel>(`https://meryamtest-001-site1.etempurl.com/api/orders/userOrders?page=${this.page}&pageSize=${this.pageSize}`,
      { headers: headers })
      .subscribe(res => {
        this.isLoadingSearch = false;

        this.orders = res.orders;
        this.totalCount = res.totalCount;
      });
  }
  onPageChange(newPage: number) {
    this.page = newPage;
    this.loadOrders();
  }
  openEditModal() {
    this.editUser = { ...this.user };
    this.showModal = true;
  }

  closeModal() {
    this.showModal = false;
  }
  changeStatus(orderId: number, status: number) {
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });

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

          this.http.put(`https://meryamtest-001-site1.etempurl.com/api/orders/updateOrderStatus/${orderId}`, { status, cancelReason }, {
            headers: headers
          }).subscribe(() => {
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
        confirmButtonText: 'Yes, delete it!'
      }).then((result:any) => {
        this.isLoadingSearch = true;

        // الحالات الأخرى
        this.http.put(`https://meryamtest-001-site1.etempurl.com/api/orders/updateOrderStatus/${orderId}`, { status }).subscribe(() => {
          this.isLoadingSearch = false;

          this.toastr.success('Updated successfully ✔️')
          this.loadOrders();
        }, err => {
          this.isLoadingSearch = false;

          this.toastr.success('Error Updating Status', err.error?.message);
        });
      }
      )
    }
  }

  saveProfile() {
    this.isLoadingSearch = true;
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.http.post(`https://meryamtest-001-site1.etempurl.com/api/UserAuth/updateProfile`, this.editUser, { headers: headers }).subscribe(() => {
      this.isLoadingSearch = false;

      this.toastr.success('Updated successfully ✔️')
      this.loadProfile();
      this.showModal = false;
    }, err => {
      this.isLoadingSearch = false;

      this.toastr.success('Error Updating Status', err.error?.message);
    });
  }


  loadFavorites(): void {
    this.isFavLoading = true;
    this.favService.loadFavorites().subscribe({
      next: () => { this.isFavLoading = false; },
      error: () => { this.isFavLoading = false; }
    });
  }

  removeFavorite(productId: number): void {
    this.favService.removeFavorite(productId).subscribe({
      next: () => this.toastr.success('Removed from favorites'),
      error: () => this.toastr.error('Something went wrong')
    });
  }
  getImageUrl(base64: string): string {
    if (!base64) return '';
    const prefix =
      base64.startsWith('iVBOR') ? 'png' :
        base64.startsWith('/9j/') ? 'jpeg' :
          base64.startsWith('UklGR') ? 'webp' : 'png';

    return `data:image/${prefix};base64,${base64}`;
  }



serviceRequests: ServiceRequestForProvider[] = [];
isRequestsLoading = false;
requestFilter: 'all' | 'pending' | 'active' | 'done' = 'all';

// Cancel modal
showCancelRequestModal = false;
selectedRequest: ServiceRequestForProvider | null = null;
cancelReasonInput = '';
requestActionLoading = false;
requestActionError = '';


// ── 4. Getters (أضفها بعد المتغيرات مباشرة) ─────────────────────

  get pendingRequestsCount(): number {
    return this.serviceRequests.filter(r => r.serviceStatus === 1).length;
}

  get activeRequestsCount(): number {
    return this.serviceRequests.filter(r => r.serviceStatus === 2 || r.serviceStatus === 3).length;
}

  get doneRequestsCount(): number {
    return this.serviceRequests.filter(r => r.serviceStatus === 4 || r.serviceStatus === 5).length;
}

  get filteredRequests(): ServiceRequestForProvider[] {
    switch (this.requestFilter) {
      case 'pending': return this.serviceRequests.filter(r => r.serviceStatus === 1);
      case 'active': return this.serviceRequests.filter(r => r.serviceStatus === 2 || r.serviceStatus === 3);
      case 'done': return this.serviceRequests.filter(r => r.serviceStatus === 4 || r.serviceStatus === 5);
    default: return this.serviceRequests;
  }
}


// ── 5. Methods (أضفها داخل الكلاس) ──────────────────────────────

loadServiceRequests(): void {
  this.isRequestsLoading = true;
  this.servicesService.getMyRequests().subscribe({
    next: data => { this.serviceRequests = data; this.isRequestsLoading = false; },
    error: () => { this.isRequestsLoading = false; }
  });
}

// تغيير الحالة بدون إلغاء (Accept / Shipped / Delivered)
  changeRequestStatus(req: ServiceRequestForProvider, newStatus: number): void {
    this.servicesService.updateStatus(req.orderId, req.serviceOfferingId, { status: newStatus }).subscribe({
    next: () => {
      this.toastr.success('Status updated ✔️');
      req.serviceStatus = newStatus;   // تحديث فوري بدون re-fetch
    },
    error: err => this.toastr.error(err.error?.message || 'Failed to update status')
  });
}

// فتح modal الإلغاء
openCancelRequestModal(req: ServiceRequestForProvider): void {
  this.selectedRequest = req;
  this.cancelReasonInput = '';
  this.requestActionError = '';
  this.showCancelRequestModal = true;
}

closeCancelRequestModal(): void {
  this.showCancelRequestModal = false;
  this.selectedRequest = null;
}

// تأكيد الإلغاء
confirmCancelRequest(): void {
  if(!this.selectedRequest || !this.cancelReasonInput.trim()) return;

  this.requestActionLoading = true;
  this.requestActionError = '';

  this.servicesService.updateStatus(this.selectedRequest.orderId, this.selectedRequest.serviceOfferingId, {
    status: 5,
    cancelReason: this.cancelReasonInput.trim()
  }).subscribe({
    next: () => {
      this.requestActionLoading = false;
      this.showCancelRequestModal = false;
      this.toastr.success('Request cancelled.');
      this.selectedRequest!.serviceStatus = 5;
      this.selectedRequest!.cancelReason = this.cancelReasonInput;
      this.selectedRequest = null;
    },
    error: err => {
      this.requestActionLoading = false;
      this.requestActionError = err.error?.message || 'Something went wrong.';
    }
  });
}
}
