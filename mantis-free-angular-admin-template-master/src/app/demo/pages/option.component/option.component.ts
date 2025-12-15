import { Component, OnInit, inject } from '@angular/core';

import Swal from 'sweetalert2';
import { HttpClientModule } from '@angular/common/http';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NzIconModule } from 'ng-zorro-antd/icon';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { CardComponent } from '../../../theme/shared/components/card/card.component';
import { OptionService } from '../../../service/option.service';
import { ToastrService } from 'ngx-toastr';
import { OptionModel, OptionValueModel } from '../../../model-view/product_model';

@Component({
  selector: 'app-option.component',
  imports: [RouterModule, FormsModule, HttpClientModule,
    CommonModule, CardComponent,
    NzSpinModule, NzIconModule],  templateUrl: './option.component.html',
  styleUrl: './option.component.scss'
})



export class OptionComponent implements OnInit {
  options: any[] = [];
  search: string = '';
  selectedOption: OptionModel = new OptionModel();
  showModal: boolean = false;
  private optionService = inject(OptionService);

  isLoadingSearch = false;
  toastr = inject(ToastrService);

  ngOnInit() {
    this.loadOptions();
  }

  loadOptions() {
    this.isLoadingSearch = true;

    this.optionService.getOptions(this.search).subscribe(res => {
      this.isLoadingSearch = false;

      this.options = res
    });
  }

  openAddModal() {
    this.selectedOption = new OptionModel();
    this.showModal = true;
  }

  openEditModal(option: any) {
    this.selectedOption = JSON.parse(JSON.stringify(option));
    this.showModal = true;
  }

  saveOption() {
    if (this.selectedOption.id) {
      this.isLoadingSearch = true;

      this.optionService.updateOption(this.selectedOption.id, this.selectedOption)
        .subscribe({
          next: (res) => {

            this.toastr.success('Option updates ✔️')

            this.isLoadingSearch = false;
            this.loadOptions(); this.showModal = false;
          },
          error: (err) => {
            this.isLoadingSearch = false;

            const msg = err.error?.message || 'Something went wrong';
            this.toastr.error(msg)

          }
       
        });
    } else {
      this.isLoadingSearch = true;

      this.optionService.addOption(this.selectedOption)
        .subscribe({
          next: (res) => {

            this.toastr.success('Option created ✔️')

            this.isLoadingSearch = false;
            this.loadOptions(); this.showModal = false;
          },
          error: (err) => {
            this.isLoadingSearch = false;

            const msg = err.error?.message || 'Something went wrong';
            this.toastr.error(msg)

          }
        });
   
    }
  }

  deleteOption(option: any) {
    Swal.fire({
      title: 'Are you sure?',
      text: 'This will delete the option!',
      icon: 'warning',
      showCancelButton: true,
      confirmButtonText: 'Yes, delete it!'
    }).then(result => {
      if (result.isConfirmed) {
        this.isLoadingSearch = true;

        this.optionService.deleteOption(option.id).subscribe(() => {
          this.isLoadingSearch = false;
          this.toastr.success('Option Deleted ✔️')

          this.loadOptions()
        });
      }
    });
  }

  addValue() {
    const optionValue = new OptionValueModel(); // استخدام new
    optionValue.value = '';
    this.selectedOption.values.push(optionValue);
  }


  removeValue(index: number) {
    this.selectedOption.values.splice(index, 1);
  }
}
