
// service-detail.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ServiceOffering, ServicesService } from '../../services/Services';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-service-detail',
  standalone: true,
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  providers: [ServicesService],
  styleUrl: './service-detail.scss',

  templateUrl: './service-detail.html'
})
export class ServiceDetail implements OnInit {

  service: ServiceOffering | null = null;
  isLoadingSearch = true;
  adding = false;
  notes = '';
  successMessage = '';
  errorMessage = '';

  constructor() { }

  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private servicesService = inject(ServicesService);


  ngOnInit() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.servicesService.getById(id).subscribe({
      next: (data) => { this.service = data; this.isLoadingSearch = false; },
      error: () => { this.isLoadingSearch = false; }
    });
  }





  addToCart() {
    if (!this.service) return;
    this.adding = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.servicesService.addToCart({
      serviceOfferingId: this.service.id,
      notes: this.notes
    }).subscribe({
      next: () => {
        this.successMessage = 'Service added to cart successfully!';
        this.adding = false;
        this.notes = '';          // تصفير الملاحظات
      },
      error: (err) => {
        this.errorMessage = err.error?.message || 'Something went wrong';
        this.adding = false;
      }
    });
  }
}
