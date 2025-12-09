import { CommonModule } from '@angular/common';

import { HttpClientModule } from '@angular/common/http';
import { Component, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, Router } from '@angular/router';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { MainProductsFilterModel, MainProductsModel } from '../../../model-view/Main_products_model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { MainProductsService } from '../../../service/main-products.service';

@Component({
  selector: 'app-main-products.component',
  imports: [RouterModule, FormsModule, HttpClientModule, CommonModule, CardComponent],
  templateUrl: './main-products.component.html',
  styleUrl: './main-products.component.scss'
})
export class MainProductsComponent {
  private MainProductsService = inject(MainProductsService);
  private modalService = inject(NgbModal);
  private router = inject(Router);
  MainProductsFilterInput: MainProductsFilterModel = new MainProductsFilterModel();
  mainProductInput: MainProductsModel = new MainProductsModel();
  mainProductList: MainProductsModel[] = [];
  currnteProduct: number;
  ngOnInit() {
    console.log('✅ تم تحميله!');
    this.getMainProductsList()
  }


  getMainProductsList() {
    this.MainProductsService.mainProducts(this.MainProductsFilterInput).subscribe({
      next: (res) => {        
        if (res) {
          this.mainProductList = res
        }
      },
      error: (err) => console.error('❌  failed', err)

    });

  }

  open(content: any, mainproduct: MainProductsModel = null) {
    if (mainproduct) {
      this.currnteProduct = mainproduct.id;
      this.mainProductInput = structuredClone(mainproduct);
    } else {
      this.mainProductInput =new  MainProductsModel();
    }
    this.modalService.open(content);
  }

  save() {
    if (!this.currnteProduct) {
      this.MainProductsService.mainProductCreate(this.mainProductInput).subscribe({
        next: (res) => {
          //if (res) {
          //}
        },
        error: (err) => console.error('❌  failed', err)

      });

    } else {
      this.MainProductsService.mainProductEdit(this.mainProductInput).subscribe({
        next: (res) => {
          //if (res) {
          //}
        },
        error: (err) => console.error('❌  failed', err)

      });



    }
   
 };












}
