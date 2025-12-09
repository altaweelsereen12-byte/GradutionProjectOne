import { Component, inject, OnInit } from '@angular/core';
import { OptionModel, OptionValueModel, ProductCreateDto } from '../../../../model-view/product_model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { MainProductsService } from '../../../../service/main-products.service';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { CardComponent } from '../../../../theme/shared/components/card/card.component';
import { HttpClientModule } from '@angular/common/http';

@Component({
  selector: 'app-manage-product',
  standalone: true,
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, CardComponent],
  templateUrl: './manage-product.component.html',
  styleUrls: ['./manage-product.component.scss'] // صححت من styleUrl
})
export class ManageProductComponent implements OnInit {

  private ProductsService = inject(MainProductsService);
  private modalService = inject(NgbModal);
  private route = inject(ActivatedRoute); // صححت

  allOptionValues: OptionValueModel[] = [];
  allOptions: OptionModel[] = [];
  products: any[] = [];
  totalPages: number = 1;
  page: number = 1;
  product: ProductCreateDto = new ProductCreateDto();
  imagePreviews: string[] = [];
  id:number
  constructor() { }

  ngOnInit(): void {
    this.loadAllValues();
    this.loadAllOptions();

    // التقاط ID من URL
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.id = Number(idParam);
      this.loadProduct(this.id);
    }
  }

  loadProduct(id: number) {
    this.ProductsService.getProduct(id).subscribe({
      next: (res) => this.product = res,
      error: (err) => console.error(err)
    });
  }

  loadAllOptions() {
    this.ProductsService.getOptionSelect().subscribe(res => this.allOptions = res);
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
    if (this.product.id) {
      // إذا عندنا id → تعديل المنتج
      this.ProductsService.UpdateProduct(this.product).subscribe({
        next: (res) => {
          alert('Product updated successfully!');
          console.log(res);
        },
        error: (err) => {
          console.error('Error updating product:', err);
          alert('Failed to update product!');
        }
      });
    } else {
      // إذا ما عندنا id → إنشاء منتج جديد
      this.ProductsService.createProduct(this.product).subscribe({
        next: (res) => {
          alert('Product added successfully!');
          console.log(res);
        },
        error: (err) => {
          console.error('Error creating product:', err);
          alert('Failed to create product!');
        }
      });
    }
  }



  saveProduct() {
    // يمكن تملئيها لاحقاً
  }
}
