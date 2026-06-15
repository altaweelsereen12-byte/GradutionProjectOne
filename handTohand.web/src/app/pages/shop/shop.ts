 import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, RouterModule } from '@angular/router';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NgxSliderModule, Options } from '@angular-slider/ngx-slider';
import { ToastrService } from 'ngx-toastr';
import { SearchFilterModel, SearchProductResultDto, ProductResultItemDto, ProductCreateDto, SubProductsModel, OptionValuesModel, OptionsModel } from '../../guards/product.mode';
import { FavoritesService } from '../../services/favorite.service';


@Component({
  selector: 'app-shop',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  providers: [FavoritesService],
  templateUrl: './shop.html',
  styleUrl: './shop.scss'
})
export class Shop implements OnInit {
  filters: SearchFilterModel = new SearchFilterModel()
  resultProduct: SearchProductResultDto<ProductResultItemDto> = new SearchProductResultDto<ProductResultItemDto>()
  allOptions: OptionsModel[] = []; // جلب جميع الخيارات المتاحة من API أو ثابتة
  allOptionValues: OptionValuesModel[] = []; // جلب جميع الخيارات المتاحة من API أو ثابتة
  products: any[] = [];
  totalPages: number = 1;
  page: number = 1;
  toastr = inject(ToastrService);
  isLoadingSearch = false;
  route = inject(ActivatedRoute);

  product: ProductCreateDto = new ProductCreateDto();
  imagePreviews: string[] = [];
  router: any;
  id: number;
  subId: number;
  subProducts: SubProductsModel[]
  isFilterOpen = false;
  private http = inject(HttpClient);
  public favService = inject(FavoritesService);

  toggleFilter() {
    this.isFilterOpen = !this.isFilterOpen;
  }

  toggleOption(id: number, event: any) {
    if (event.target.checked) {
      // أضف الـ id إذا مش موجود
      if (!this.filters.optionValueIds.includes(id)) {
        this.filters.optionValueIds.push(id);
      }
    } else {
      // احذف الـ id إذا غير محدد
      this.filters.optionValueIds = this.filters.optionValueIds.filter(v => v !== id);
    }
  }

  // تحقق إذا الـ id محدد
  isSelected(id: number): boolean {
    return this.filters.optionValueIds.includes(id);
  }
  // UI
  filterOpen = false;
  priceOptions: Options = {
    floor: 0,
    ceil: 1000,
    step: 10
  };
  // FILTER DTO
 

  // PRICE SLIDER OPTIONS


  constructor() { }

  ngOnInit(): void {



    this.route.paramMap.subscribe(params => {
      const id = parseInt(params.get('id') ?? '0', 10);
      console.log("lflfs")
      console.log(id)
      this.subId = id;
    });

    console.log("lflfs")
    console.log(this.subId)
    if (this.subId) {
      this.filters = new SearchFilterModel();
      this.filters.subProduct = this.subId;
      this.filters.page = 1;

      this.loadProducts();
    } else {
      this.filters = new SearchFilterModel();
      this.filters.page = 1;

      this.loadProducts();

    }
    this.loadAllOptions();
    this.AllsubProducts();
    
  }
  loadAllOptions() {
    // مثال: جلب الخيارات من API
    this.http.get<OptionsModel[]>('https://meryamtest-001-site1.etempurl.com/api/Products/option').subscribe(res => this.allOptions = res);
  }
  

  AllsubProducts() {
    this.http.get<SubProductsModel[]>('https://meryamtest-001-site1.etempurl.com/api/Products/getsubProducts').subscribe(res => this.subProducts = res);
  }
  loadAllValues() {
    // مثال: جلب الخيارات من API
    this.http.get<OptionValuesModel[]>('https://meryamtest-001-site1.etempurl.com/api/Products/optionValues').subscribe(res => this.allOptionValues = res);
  }

  openedOptionId: number | null = null;

  toggleOptionGroup(optionId: number) {
    this.openedOptionId =
      this.openedOptionId === optionId ? null : optionId;
  }

  //toggleOption(id: number): void {
  //  const index = this.filters.optionValueIds.indexOf(id);
  //  index > -1
  //    ? this.filter.optionValueIds.splice(index, 1)
  //    : this.filter.optionValueIds.push(id);
  //}

  applyFilter(): void {
    this.filters.page = 1;
    this.loadProducts();
    this.filterOpen = false;
  }

  changePage(page: number): void {
    if (page < 1) return;
    this.filters.page = page;
    this.loadProducts();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }
  
  getImageUrl(base64: string): string {
    let prefix = 'data:image/';
    if (base64) {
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
    return '';
  }
  loadProducts(): void {
    this.isLoadingSearch = true;

    this.resultProduct.items = [];
    this.http.post<any>('https://meryamtest-001-site1.etempurl.com/api/products/searchUser', this.filters)
.subscribe(res => {
      if (res) {
        this.resultProduct.items = res.items.map((p: any) => ({
          ...p,
          currentSlide: 0 // إضافة خاصية currentSlide لكل منتج
        }));
        this.isLoadingSearch = false;

        console.log(this.resultProduct.totalPages)
        this.resultProduct.totalPages = Math.ceil(res.totalCount / this.filters.pageSize);
        this.resultProduct.page = res.page;
        
        this.favService.loadFavorites().subscribe();

      }
    });
  }

  toggleFavorite(event: Event, product: any): void {
    event.preventDefault();
    event.stopPropagation();

    this.favService.toggleFavorite(product.id).subscribe({
      next: (result: any) => {
        this.toastr.success('Product added to favorite');
      },
      error: () => {
        this.toastr.error('Please try again later');
      }
    });
  }
}
