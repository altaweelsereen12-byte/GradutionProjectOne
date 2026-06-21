/* eslint-disable @typescript-eslint/no-unused-vars */
import { OptionModel, OptionValueModel, ProductCreateDto, ProductResultItemDto, SearchFilterModel, SearchProductResultDto, SubProductModel } from '../../../model-view/product_model';
import { CommonModule } from '@angular/common';
import { ActivatedRoute } from '@angular/router';
import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { RouterModule } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { MainProductsService } from '../../../service/main-products.service';
import { FontAwesomeModule } from '@fortawesome/angular-fontawesome';
import { ToastrService } from 'ngx-toastr';
import { admainModel } from '../../../model-view/admain_model';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
@Component({
  selector: 'app-product.component',
  imports: [RouterModule, FormsModule, NzSpinModule, NzIconModule, HttpClientModule, CommonModule,
    FontAwesomeModule,CardComponent],
  templateUrl: './product.component.html',
  styleUrl: './product.component.scss'
})
export class ProductComponent {
  private ProductsService = inject(MainProductsService);

  filters: SearchFilterModel = new SearchFilterModel()
  resultProduct: SearchProductResultDto<ProductResultItemDto> = new SearchProductResultDto<ProductResultItemDto>()
  allOptions: OptionModel[] = []; // جلب جميع الخيارات المتاحة من API أو ثابتة
  allOptionValues: OptionValueModel[] = []; // جلب جميع الخيارات المتاحة من API أو ثابتة
  products: any[] = [];
  totalPages: number = 1;
  page: number = 1;
  private modalService = inject(NgbModal);
  toastr = inject(ToastrService);
  isLoadingSearch = false;

  product: ProductCreateDto = new ProductCreateDto();
  imagePreviews: string[] = [];
    route: any;
  id: number;
  subProducts: SubProductModel[]
  admains: admainModel[]
  constructor() {
    this.filters = new SearchFilterModel();
    this.filters.pageSize = 10;
    this.filters.page = 1;

}


  ngOnInit() {
    this.loadAllOptions();
    this.searchProducts();
    this.AllsubProducts();
    this.Alladmains();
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
  deleteProduct(id:number) {
    this.isLoadingSearch = true;
    this.ProductsService.deleteProduct(id).subscribe({
      next: (data) => {

        if (data) {

          this.isLoadingSearch = false;
          this.toastr.success("deleted successfully");
          this.searchProducts();
        }
      },
      error: (err) => {
        this.isLoadingSearch = false;

        this.toastr.error("deleted failed");
      }
    });
  
  }
  getTotalQuantity(variants: any[]): number {
    return variants.reduce((sum, v) => sum + v.quantity, 0);
  }
  loadAllOptions() {
    // مثال: جلب الخيارات من API
    this.ProductsService.getOptionSelect().subscribe(res => this.allOptions = res);
  }

  loadAllValues() {
    // مثال: جلب الخيارات من API
    this.ProductsService.getOptionValuesSelect().subscribe(res => this.allOptionValues = res);
  }
  
  searchProducts() {
    this.isLoadingSearch = true;
    console.log(this.filters);
      this.resultProduct.items = [];
      this.ProductsService.searchProduct(this.filters).subscribe(res => {
        if (res) {
          this.resultProduct.items = res.items.map((p: any) => ({
            ...p,
            currentSlide: 0 // إضافة خاصية currentSlide لكل منتج
          }));
          this.isLoadingSearch = false;

          console.log(this.resultProduct.totalPages)
          this.resultProduct.totalPages = Math.ceil(res.totalCount / this.filters.pageSize);
          this.resultProduct.page = res.page;
        }
      });
    }

  
  prevSlide(product: any) {
    if (!product.images || !product.images.length) return;

    if (product.currentSlide > 0) {
      product.currentSlide--;
    } else {
      product.currentSlide = product.images.length - 1; // العودة للصورة الأخيرة
    }
  }

  nextSlide(product: any) {
    if (!product.images || !product.images.length) return;

    if (product.currentSlide < product.images.length - 1) {
      product.currentSlide++;
    } else {
      product.currentSlide = 0; // العودة للصورة الأولى
    }
  }


  prevPage() {
    if (this.page > 1) {
      this.filters.page--;
      this.page = this.filters.page;

      this.searchProducts();
    }
  }


  nextPage() {
    debugger
    if (this.page < this.resultProduct.totalPages) {
      this.filters.page++;
      this.page = this.filters.page;
      this.searchProducts();
    }
  }
  open(content: any, product: ProductCreateDto = null) {
    if (product) {
      this.product.id = product.id;
      this.product = structuredClone(product);
    } else {
      this.product = new ProductCreateDto();
    }
    this.modalService.open(content);
  }

  onImagesSelected(event: any) {
    const files = event.target.files;
    for (let i = 0; i < files.length; i++) {
      const file = files[i];
      this.product.images.push(file);

      const reader = new FileReader();
      reader.onload = (e: any) => this.imagePreviews.push(e.target.result);
      reader.readAsDataURL(file);
    }
  }

  removeImage(img: string) {
    const index = this.imagePreviews.indexOf(img);
    if (index >= 0) {
      this.imagePreviews.splice(index, 1);
      this.product.images.splice(index, 1);
    }
  }

  addVariant() {
    this.product.variants.push({ sku: '', price: 0, quantity: 0, barcode: '', optionValueIds: [] });
  }

  removeVariant(index: number) {
    this.product.variants.splice(index, 1);
  }

  submit() {
   

    //this.productService.createProduct(formData).subscribe(res => {
    //  alert('Product added successfully!');
    //});
  }


  AllsubProducts() {
    this.ProductsService.subProductsSelect().subscribe(res => this.subProducts = res);
  }
  Alladmains() {
    this.ProductsService.admainsSelect().subscribe(res => this.admains = res);
  }





  saveProduct() { }
}
