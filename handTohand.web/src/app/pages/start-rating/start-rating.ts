import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { HttpClientModule } from '@angular/common/http';
import { Component, EventEmitter, Input, Output } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule } from '@angular/router';
import { NzSpinModule } from 'ng-zorro-antd/spin';

@Component({
  selector: 'app-start-rating',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule],
  templateUrl: './start-rating.html',
  styleUrl: './start-rating.scss'
})
export class StartRating {
  @Input() current = 0;       // التقييم الحالي 0-5
  @Input() readonly = false;   // عرض فقط بدون تفاعل
  @Input() showLabel = true;

  @Output() rated = new EventEmitter<number>();

  stars = [1, 2, 3, 4, 5];
  hovered = 0;

  ngOnChanges() { this.hovered = 0; }

  select(star: number) {
    this.current = star;
    this.rated.emit(star);
  }
}
