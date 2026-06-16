import { CommonModule } from '@angular/common';
import { IconService, IconDirective } from '@ant-design/icons-angular';
import {
  FallOutline,
  GiftOutline,
  MessageOutline,
  RiseOutline,
  SettingOutline
} from '@ant-design/icons-angular/icons';
import { CardComponent } from 'src/app/theme/shared/components/card/card.component';
import { Component, OnInit, AfterViewInit, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Chart } from 'chart.js/auto';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { LoginService } from '../../../service/login-service';

@Component({
  selector: 'app-default',
  imports: [CommonModule, CardComponent, IconDirective, NzIconModule],
  templateUrl: './default.component.html',
  styleUrls: ['./default.component.scss']
})
export class DefaultComponent implements OnInit, AfterViewInit {
  private iconService = inject(IconService);
  private http = inject(HttpClient);
  private loginservice = inject(LoginService);
  today: Date;
  tokenuser: any;

  // ── Orders ────────────────────────────────────────────────────────────────
  productsWithOrdersToday = 0;
  pendingOrders = 0;
  processingOrders = 0;
  shippedOrders = 0;
  deliveredOrders = 0;
  cancelledOrders = 0;

  // ── Users ─────────────────────────────────────────────────────────────────
  usersToday = 0;
  adminsCount = 0;

  // ── Services ✅ ───────────────────────────────────────────────────────────
  totalServiceRequestsToday = 0;
  pendingServices = 0;
  acceptedServices = 0;
  rejectedServices = 0;
  topServices: {
    serviceId: number;
    title: string;
    category: string;
    price: number;
    imageUrl: string;
    totalRequested: number;
  }[] = [];

  // ── Chart ─────────────────────────────────────────────────────────────────
  salesChart!: Chart;

  // ── Top Products Table ────────────────────────────────────────────────────
  topProducts: { productName: string; totalOrdered: number }[] = [];

  private apiUrl = 'https://meryamtest-001-site1.etempurl.com/api/admin/dashboard';

  constructor() {
    this.iconService.addIcon(
      ...[RiseOutline, FallOutline, SettingOutline, GiftOutline, MessageOutline]
    );
    this.today = new Date()
  }

  ngOnInit(): void {
    this.tokenuser = this.loginservice.getLoggedInUser();
    this.loadDashboardCounters();
    this.loadUsersInfo();
    this.loadTopProducts();
    this.loadServicesSummary();   // ✅ جديد
    this.loadTopServices();       // ✅ جديد
  }

  ngAfterViewInit(): void {
    this.loadMonthlySalesChart();
  }

  // ── Dashboard counters ────────────────────────────────────────────────────
  loadDashboardCounters(): void {
    this.http.get<any>(`${this.apiUrl}/orders-summary`).subscribe(res => {
      this.productsWithOrdersToday = res.totalOrdersToday ?? 0;
      this.pendingOrders = res.pending ?? 0;
      this.processingOrders = res.processing ?? 0;
      this.shippedOrders = res.shipped ?? 0;
      this.deliveredOrders = res.delivered ?? 0;
      this.cancelledOrders = res.cancelled ?? 0;
    });
  }

  // ── Users & admins ────────────────────────────────────────────────────────
  loadUsersInfo(): void {
    this.http.get<any>(`${this.apiUrl}/users-summary`).subscribe(res => {
      this.usersToday = res.usersToday ?? 0;
      this.adminsCount = res.adminsCount ?? 0;
    });
  }

  // ── Monthly sales chart ───────────────────────────────────────────────────
  loadMonthlySalesChart(): void {
    this.http.get<any[]>(`${this.apiUrl}/monthly-sales`).subscribe(data => {
      const labels = data.map(x => `Day ${x.day}`);
      const values = data.map(x => x.totalSales);

      if (this.salesChart) this.salesChart.destroy();

      this.salesChart = new Chart('salesChart', {
        type: 'line',
        data: {
          labels,
          datasets: [{
            label: 'Sales',
            data: values,
            tension: 0.4,
            fill: true,
            borderColor: '#4a90d9',
            backgroundColor: 'rgba(74,144,217,0.15)'
          }]
        },
        options: {
          responsive: true,
          plugins: { legend: { display: false } },
          scales: { y: { beginAtZero: true } }
        }
      });
    });
  }

  // ── Top products ──────────────────────────────────────────────────────────
  loadTopProducts(): void {
    this.http.get<any[]>(`${this.apiUrl}/top-products`).subscribe(res => {
      this.topProducts = res;
    });
  }

  // ── ✅ Services summary ───────────────────────────────────────────────────
  loadServicesSummary(): void {
    this.http.get<any>(`${this.apiUrl}/services-summary`).subscribe(res => {
      this.totalServiceRequestsToday = res.totalRequestsToday ?? 0;
      this.pendingServices = res.pending ?? 0;
      this.acceptedServices = res.accepted ?? 0;
      this.rejectedServices = res.rejected ?? 0;
    });
  }

  // ── ✅ Top services ───────────────────────────────────────────────────────
  loadTopServices(): void {
    this.http.get<any[]>(`${this.apiUrl}/top-services`).subscribe(res => {
      this.topServices = res;
    });
  }
}
