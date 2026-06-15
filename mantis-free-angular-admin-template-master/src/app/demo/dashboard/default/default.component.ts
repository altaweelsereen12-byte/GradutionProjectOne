// angular import
import { CommonModule } from '@angular/common';

// project import


// icons
import { IconService, IconDirective } from '@ant-design/icons-angular';
import { FallOutline, GiftOutline, MessageOutline, RiseOutline, SettingOutline } from '@ant-design/icons-angular/icons';
import { CardComponent } from 'src/app/theme/shared/components/card/card.component';

import { Component, Inject, OnInit, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Chart } from 'chart.js/auto';
import { Dashboard, OrdersSummary } from '../../../model-view/dashboard_mmode';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { LoginService } from '../../../service/login-service';

@Component({
  selector: 'app-default',
  imports: [
    CommonModule,
    CardComponent,
    IconDirective,
    NzIconModule
  ],
  templateUrl: './default.component.html',
  styleUrls: ['./default.component.scss']
})
export class DefaultComponent {
  private iconService = inject(IconService);
  OrdersSummary: OrdersSummary = new OrdersSummary();
  Dashboard: Dashboard = new Dashboard()
  tokenuser: any;
  


  // constructor
  constructor() {
    this.iconService.addIcon(...[RiseOutline, FallOutline, SettingOutline, GiftOutline, MessageOutline]);
  }
  private http = inject(HttpClient);

  private loginservice = inject(LoginService);


  // ================== COUNTERS ==================
  productsWithOrdersToday = 0;

  pendingOrders = 0;
  processingOrders = 0;
  shippedOrders = 0;
  deliveredOrders = 0;
  cancelledOrders = 0;

  usersToday = 0;
  adminsCount = 0;

  // ================== CHART ==================
  salesChart!: Chart;

  // ================== TABLE ==================
  topProducts: {
    productName: string;
    totalOrdered: number;
  }[] = [];

  private apiUrl = 'https://meryamtest-001-site1.etempurl.com/api/admin/dashboard';


  ngOnInit(): void {
    this.loadDashboardCounters();
    this.loadUsersInfo();
    this.loadMonthlySalesChart();
    this.loadTopProducts();

    this.tokenuser=  this.loginservice.getLoggedInUser();

  }
 

  // ================== DASHBOARD COUNTERS ==================
  loadDashboardCounters() {
    this.http.get<any>(`${this.apiUrl}/orders-summary`).subscribe(res => {
      this.productsWithOrdersToday = res.totalOrdersToday;

      this.pendingOrders = res.pending;
      this.processingOrders = res.processing;
      this.shippedOrders = res.shipped;
      this.deliveredOrders = res.delivered;
      this.cancelledOrders = res.cancelled;
    });
  }

  // ================== USERS & ADMINS ==================
  loadUsersInfo() {
    this.http.get<any>(`${this.apiUrl}/users-summary`).subscribe(res => {
      this.usersToday = res.usersToday;
      this.adminsCount = res.adminsCount;
    });
  }

  // ================== MONTHLY SALES CHART ==================
  loadMonthlySalesChart() {
    this.http.get<any[]>(`${this.apiUrl}/monthly-sales`).subscribe(data => {

      const labels = data.map(x => x.day);
      const values = data.map(x => x.totalSales);

      if (this.salesChart) {
        this.salesChart.destroy();
      }

      this.salesChart = new Chart('salesChart', {
        type: 'line',
        data: {
          labels,
          datasets: [{
            label: 'Monthly Sales',
            data: values,
            tension: 0.4,
            fill: true
          }]
        },
        options: {
          responsive: true,
          plugins: {
            legend: { display: false }
          },
          scales: {
            y: {
              beginAtZero: true
            }
          }
        }
      });
    });
  }

  // ================== TOP PRODUCTS ==================
  loadTopProducts() {
    this.http.get<any[]>(`${this.apiUrl}/top-products`).subscribe(res => {
      this.topProducts = res;
    });
  }
}
