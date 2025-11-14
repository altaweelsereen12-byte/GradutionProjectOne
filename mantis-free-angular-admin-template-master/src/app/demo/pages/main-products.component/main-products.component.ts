import { CommonModule } from '@angular/common';

import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { MainProductsService } from '../../../service/main-products.service';
import { MainProductsFilterModel, MainProductsModel } from '../../../model-view/Main_products_model';

@Component({
  selector: 'app-main-products.component',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, CardComponent],
  templateUrl: './main-products.component.html',
  styleUrl: './main-products.component.scss'
})
export class MainProductsComponent {
  private MainProductsService = inject(MainProductsService);
  private router = inject(Router);
  MainProductsFilterInput: MainProductsFilterModel = new MainProductsFilterModel();
  mainProductList: MainProductsModel[] = [];
  ngOnInit() {
    console.log('✅ تم تحميله!');
    this.getMainProductsList()
  }

  
  getMainProductsList() {
    this.MainProductsService.mainProducts(this.MainProductsFilterInput).subscribe({
      next: (res) => {
        debugger
        if (res) {
          this.mainProductList = res
       

         
        }
      },
      error: (err) => console.error('❌ login failed', err)

    });



  }












}
