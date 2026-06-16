import { Component, inject, OnInit } from '@angular/core';
import { OptionModel, OptionValueModel, ProductCreateDto, SubProductModel } from '../../../../model-view/product_model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { CardComponent } from '../../../../theme/shared/components/card/card.component';
import { HttpClientModule } from '@angular/common/http';
import { MainProductsService } from '../../../../service/main-products.service';
import { ToastrService } from 'ngx-toastr';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';

@Component({
  selector: 'app-manage-product',
  standalone: true,
  imports: [RouterModule, FormsModule,
    HttpClientModule, CommonModule,
    CardComponent, NzSpinModule,
    NzIconModule],
  templateUrl: './manage-product.component.html',
  styleUrls: ['./manage-product.component.scss'] // صححت من styleUrl
})
export class ManageProductComponent implements OnInit {

  private ProductsService = inject(MainProductsService);
  private modalService = inject(NgbModal);
  private route = inject(ActivatedRoute);
  // صححت
  toastr = inject(ToastrService);
  private router = inject(Router);
  allOptionValues: OptionValueModel[] = [];
  allOptions: OptionModel[] = [];
  products: any[] = [];
  totalPages: number = 1;
  page: number = 1;
  product: ProductCreateDto = new ProductCreateDto();
  imagePreviews: string[] = [];
  id:number
  subProducts: SubProductModel[];
  isView: boolean = false;
  isLoadingSearch = false;

  constructor() { }

  ngOnInit(): void {
    this.loadAllValues();
    this.loadAllOptions();
    this.AllsubProducts()
    // التقاط ID من URL
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.id = Number(idParam);
      this.loadProduct(this.id);
    }

    this.isView = this.route.snapshot.data['isView'];
  }
  getImageUrl(base64: string): string {
    if (!base64) return '';

    // إذا السلسلة تبدأ بـ "data:image/"، نرجعها كما هي
    if (base64.startsWith('data:image/')) {
      return base64;
    }

    // نحدد النوع بناءً على البادئة الخاصة بالـ base64
    let prefix = 'data:image/';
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


  loadProduct(id: number) {
    this.isLoadingSearch = true;

    this.ProductsService.getProduct(id).subscribe({
      next: (res) => {
        this.isLoadingSearch = false;

        this.product = res
        if (this.product.images) {
          this.product.images.forEach(x => {
            this.imagePreviews.push(x.imageUrl);

          })
        }
      },
      error: (err) => console.error(err)
    });
  }

  loadAllOptions() {
    this.ProductsService.getOptionSelect().subscribe(res => this.allOptions = res);
  }
  AllsubProducts() {
    this.ProductsService.subProductsSelect().subscribe(res => this.subProducts = res);
  }

  loadAllValues() {
    this.ProductsService.getOptionValuesSelect().subscribe(res => this.allOptionValues = res);
  }

  getTotalQuantity(variants: any[]): number {
    return variants.reduce((sum, v) => sum + v.quantity, 0);
  }

  open(content: any, product: ProductCreateDto = null) {
    if (product) {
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

      const reader = new FileReader();
      reader.onload = (e: any) => {
        const base64 = e.target.result as string;
        this.product.images.push({
          id: null, // أو تتركها undefined إذا سيتم تحديدها من السيرفر
          imageUrl: null,
          file: file
        });
        // حفظ للعرض
        this.imagePreviews.push(base64);

        // حفظ بالمنتج كـ Base64
     
      };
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
  createFormData(product: ProductCreateDto): FormData {
  const formData = new FormData();

  formData.append('name', product.name || '');
  formData.append('description', product.description || '');
  formData.append('basePrice', product.basePrice?.toString() || '0');
  formData.append('subProduct', product.subProduct?.toString());

  // Option Value Ids
  product.optionValueIds.forEach((id, index) => {
    formData.append(`optionValueIds[${index}]`, id?.toString());
  });

  // Variants
  product.variants.forEach((variant, vIndex) => {
    if (variant.sku) formData.append(`variants[${vIndex}].sku`, variant.sku);
    formData.append(`variants[${vIndex}].price`, variant.price?.toString());
    formData.append(`variants[${vIndex}].quantity`, variant.quantity?.toString());
    if (variant.barcode) formData.append(`variants[${vIndex}].barcode`, variant.barcode);
    variant.optionValueIds.forEach((id, iIndex) => {
      formData.append(`variants[${vIndex}].optionValueIds[${iIndex}]`, id?.toString());
    });
  });

  // Images
  product.images.forEach((img, iIndex) => {
    if (img.file) {
      formData.append(`images[${iIndex}].file`, img.file, img.file?.name);
    }
    if (img.imageUrl) {
      formData.append(`images[${iIndex}].imageUrl`, img.imageUrl);
    }
  });

  return formData;
}

  submit() {
    this.isLoadingSearch = true;

    const formData = new FormData();

    // الحقول العادية
    formData.append('name', this.product.name || '');
    formData.append('description', this.product.description || '');
    formData.append('basePrice', this.product.basePrice?.toString() || '0');
    formData.append('subProduct', this.product.subProduct?.toString());
    if (this.product.id)
      formData.append('id', this.product.id.toString());

    // OptionValueIds
    this.product.optionValueIds.forEach((id, index) => {
      formData.append(`optionValueIds[${index}]`, id?.toString());
    });

    // Variants
    this.product.variants.forEach((variant, vIndex) => {
      formData.append(`variants[${vIndex}].price`, variant.price?.toString());
      formData.append(`variants[${vIndex}].quantity`, variant.quantity?.toString());
      if (variant.sku) formData.append(`variants[${vIndex}].sku`, variant?.sku);
      if (variant.barcode) formData.append(`variants[${vIndex}].barcode`, variant?.barcode);
      if (variant.imageUrl) formData.append(`variants[${vIndex}].imageUrl`, variant?.imageUrl);

      variant.optionValueIds.forEach((optId, oIndex) => {
        formData.append(`variants[${vIndex}].optionValueIds[${oIndex}]`, optId?.toString());
      });
    });

    // الصور
    this.product.images.forEach((img, index) => {
      if (img.file) {
        formData.append('Images', img.file); // فقط Images بدون index
      }



    });

    if (this.product.id) {
      // تعديل المنتج
      this.ProductsService.UpdateProduct(formData).subscribe({
        next: (res) => {
          if (res && res.productId) {
            this.isLoadingSearch = false;

            this.toastr.success('Product updated successfully ✔️');
            console.log(res);
          } else {
            this.isLoadingSearch = false;

            this.toastr.error('Failed to update product ❌');

          }
          this.toastr.success('Product updated successfully ✔️');
          console.log(res);
        },
        error: (err) => {
          this.isLoadingSearch = false;

          console.error('Error updating product:', err);
          this.toastr.error(err.error.error);
        }
      });
    } else {
      // إنشاء منتج جديد
      this.ProductsService.createProduct(formData).subscribe({
        next: (res) => {
          if (res && res.id) {
            this.isLoadingSearch = false;

            this.toastr.success('Product added successfully ✔️');
            setTimeout(() => {
              this.router.navigate(['/products']);
            }, 3000);


            //يرحعك على الصفحة الليست 
            console.log(res);
          } else {
            this.isLoadingSearch = false;

            this.toastr.error(res.error);

          }
        },
        error: (err) => {
          this.isLoadingSearch = false;

          console.error('Error creating product:', err);
          this.toastr.error(err.error.error);
        }
      });
    }
  }


  saveProduct() {
    // يمكن تملئيها لاحقاً
  }
}
