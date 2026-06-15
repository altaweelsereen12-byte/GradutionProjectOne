import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { HttpClientModule, HttpClient } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute } from '@angular/router';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';
import { ProductResultItemDto } from '../../guards/product.mode';
import { LogedinService } from '../../services/logedin.service';

@Component({
  selector: 'app-subproduct',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  templateUrl: './subproduct.html',
  styleUrl: './subproduct.scss'
})
export class Subproduct {

  private http = inject(HttpClient);
  toastr = inject(ToastrService);
  route = inject(ActivatedRoute);
  loggedInService = inject(LogedinService);
  isLoadingSearch = false;

  id: number;
  subproducts: any[]=[];
  ngOnInit(): void {

    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.getProduct(+id);
      }
    });

  }

  getProduct(id: number) {
    this.isLoadingSearch = true;

    this.http
      .get<any[]>('https://meryamtest-001-site1.etempurl.com/api/products/getSubProductListbyMain/' + id)
      .subscribe(res => {
        this.isLoadingSearch = false;

        this.subproducts = res;
        
      });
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


}
