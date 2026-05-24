// services-list.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ServiceOffering, ServicesService } from '../../services/Services';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-services-list',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  providers: [ServicesService],
  templateUrl: './services-list.html',
  styleUrl: './services-list.scss',

})
export class ServicesList implements OnInit {

  allServices: ServiceOffering[] = [];
  filteredServices: ServiceOffering[] = [];
  isLoadingSearch = true;

  // فلتر
  searchQuery = '';
  selectedCat = '';
  categories = ['صيانة', 'تنظيف', 'توصيل', 'تدريس', 'تصميم', 'أخرى'];

  // pagination
  page = 1;
  pageSize = 9;

  constructor() { }

  private servicesService = inject(ServicesService);

  ngOnInit() {
    this.servicesService.getAll().subscribe({
      next: (data) => {
        this.allServices = data;
        this.filteredServices = data;
        this.isLoadingSearch = false;
      },
      error: () => { this.isLoadingSearch = false; }
    });
  }

  get pagedServices(): ServiceOffering[] {
    const start = (this.page - 1) * this.pageSize;
    return this.filteredServices.slice(start, start + this.pageSize);
  }

  applyFilter() {
    this.page = 1;
    this.filteredServices = this.allServices.filter(s => {
      const matchQuery = !this.searchQuery ||
        s.title.toLowerCase().includes(this.searchQuery.toLowerCase());
      const matchCat = !this.selectedCat || s.category === this.selectedCat;
      return matchQuery && matchCat;
    });
  }

  clearFilter() {
    this.searchQuery = '';
    this.selectedCat = '';
    this.filteredServices = this.allServices;
    this.page = 1;
  }

  changePage(p: number) {
    if (p < 1) return;
    const maxPage = Math.ceil(this.filteredServices.length / this.pageSize);
    if (p > maxPage) return;
    this.page = p;
  }
}
