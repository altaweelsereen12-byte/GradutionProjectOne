import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule, HttpHeaders } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';
import { ProductResultItemDto } from '../../guards/product.mode';
import { LogedinService } from '../../services/logedin.service';


@Component({
  selector: 'app-product-details',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  templateUrl: './product-details.html',
  styleUrl: './product-details.scss'
})
export class ProductDetails {

  product: ProductResultItemDto = new ProductResultItemDto();

  // options المعروضة للمستخدم
  options: any[] = [];

  // optionId => valueId
  selectedOptions: { [key: number]: number } = {};

  selectedVariant: any = null;

  quantity: number = 1;
  errorMessage = '';

  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  route = inject(ActivatedRoute);
  loggedInService = inject(LogedinService);
  isLoadingSearch = false;

  id: number;
    apiUrl: any;

  ngOnInit(): void {

    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.getProduct(+id);
      }
    });
  
  }
  getMax() {

  }

  getProduct(id: number) {
    this.isLoadingSearch = true;

    this.http
      .get<ProductResultItemDto>('https://localhost:44343/api/products/GetProductUser/' + id)
      .subscribe(res => {
        this.isLoadingSearch = false;

        this.product = res;
        this.prepareOptions();
        this.prepareOptions();
      });
  }

  // ✅ تجهيز الخيارات بشكل UX صحيح
  prepareOptions() {
    const map = new Map<number, any>();

    this.product.variants?.forEach((variant: any) => {
      variant.variantOptions.forEach((vo: any) => {
        const option = vo.optionValue.option;

        if (!map.has(option.id)) {
          map.set(option.id, {
            optionId: option.id,
            optionName: option.name,
            values: []
          });
        }

        const exists = map.get(option.id).values
          .some((v: any) => v.id === vo.optionValue.id);

        if (!exists) {
          map.get(option.id).values.push(vo.optionValue);
        }
      });
    });

    this.options = Array.from(map.values());
  }

  // ✅ اختيار قيمة
  selectOption(optionId: number, valueId: number) {
    this.selectedOptions[optionId] = valueId;
    this.errorMessage = '';
    this.findMatchingVariant();
  }

  // ✅ تحديد الـ Variant الصحيح
  findMatchingVariant() {
    const selectedValueIds = Object.values(this.selectedOptions);

    if (selectedValueIds.length !== this.options.length) {
      this.selectedVariant = null;
      return;
    }

    this.selectedVariant = this.product.variants.find((v: any) =>
      selectedValueIds.every(valId =>
        v.variantOptions.some((vo: any) => vo.optionValue.id === valId)
      )
    );
  }

  canAddToCart(): boolean {

    if (!this.product?.variants?.length) return true;
    return !!this.selectedVariant;
  }

  addToCart() {
    if (!this.canAddToCart()) {
      this.errorMessage = '⚠️ Please select all product options';
      return;

    }

    if (!this.loggedInService.isLoggedIn()) {
      this.toastr.error('You Must Login Before Add To Cart');
      return 
    }
    const token = this.loggedInService.getToken();

    const headers = new HttpHeaders({
      Authorization: `Bearer ${token}`
    });
    this.isLoadingSearch = true;

    this.http.post(`https://localhost:44343/api/cart/add`, null, {
      headers: headers,
      params: {
        productVariantId: this.selectedVariant?.id,
        quantity: this.quantity
      }
    }).subscribe({
      next: (res: any) => {
        this.isLoadingSearch = false;
        if (res != null && res.success)
          this.toastr.success('product added to cart successfuly 🛒');
        else if (res != null && !res.success){
          this.toastr.error(res.message);

        }
      },
      error: () => {
        this.isLoadingSearch = false;

        this.toastr.error('product failed to add to cart, try again later');
      }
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
}
