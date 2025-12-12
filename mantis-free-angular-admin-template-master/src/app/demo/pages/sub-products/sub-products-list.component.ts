import { Component, OnInit } from '@angular/core';
import { SubProductService } from '../../../service/sub-product.service';

@Component({
  selector: 'app-sub-products-list',
  templateUrl: './sub-products-list.component.html',
  styleUrls: ['./sub-products-list.component.scss']
})
export class SubProductsListComponent implements OnInit {
  subProducts: any[] = [];

  // حالياً ثابتين المين برودكت رقم 1 (مو مؤقتاً)
  selectedMainProductId: number = 1;

  constructor(private subProductService: SubProductService) { }

  ngOnInit(): void {
    this.loadData();
  }

  loadData(): void {
    this.subProductService.getAll(this.selectedMainProductId).subscribe({
      next: (data) => {
        this.subProducts = data;
        console.log('Sub products: ', data);
      },
      error: (err) => {
        console.error('Error loading sub products', err);
      }
    });
  }
}
