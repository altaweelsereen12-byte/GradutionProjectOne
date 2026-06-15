import { NgxSliderModule } from '@angular-slider/ngx-slider';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule, HttpHeaders } from '@angular/common/http';
import { Component, Input, inject } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { RouterModule, ActivatedRoute, Router } from '@angular/router';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { ToastrService } from 'ngx-toastr';
import { ProductResultItemDto } from '../../guards/product.mode';
import { LogedinService } from '../../services/logedin.service';
import { CommentDto, RatingStats } from '../../model/productHub-model';
import { CommentService } from '../../services/productHub';
import jwtDecode from 'jwt-decode';
import { UserToken } from '../../model/register-model';
import { StartRating } from '../start-rating/start-rating';


@Component({
  selector: 'app-product-details',
  imports: [RouterModule, FormsModule, NzSpinModule, HttpClientModule, CommonModule, NgxSliderModule, StartRating],
  templateUrl: './product-details.html',
  providers: [CommentService],
  styleUrl: './product-details.scss',
})
export class ProductDetails {

  product: ProductResultItemDto = new ProductResultItemDto();
  @Input() productId: number;
  @Input() currentUserId = '';   // مرّر الـ userId من الـ Auth Service
  @Input() currentUser = '';   // مرّر الـ userId من الـ Auth Service

  private tokenKey = 'jwtToken'; // مفتاح تخزين التوكن

  comments: CommentDto[] = [];
  ratingStats: RatingStats = { averageStars: 0, totalRatings: 0, userStars: 0 };

  newComment = '';
  replyText: { [commentId: number]: string } = {};
  loading = false;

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
  private svc = inject(CommentService);

  isLoadingSearch = false;

  id: number;
    apiUrl: any;

  ngOnInit(): void {
    this.currentUserId = this.getLoggedInUser();

    this.route.paramMap.subscribe(params => {
      const id = params.get('id');
      if (id) {
        this.getProduct(+id);
      }
    });

  }
  getLoggedInUser(): any | null {
    const token = this.getToken();
    if (!token) return null;

    try {
      const decoded = jwtDecode<UserToken>(token);
      this.currentUser = decoded.unique_name;
      return decoded.sub;
    } catch {
      return null;
    }
  }
  getToken(): string | null {
    return localStorage.getItem(this.tokenKey);
  }
  getMax() {

  }

  getProduct(id: number) {
    this.isLoadingSearch = true;

    this.http
      .get<ProductResultItemDto>('https://meryamtest-001-site1.etempurl.com/api/products/GetProductUser/' + id)
      .subscribe(res => {
        this.isLoadingSearch = false;

        this.product = res;
        this.productId = res.id
        this.prepareOptions();
        this.prepareOptions();
        this.load();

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

    this.http.post(`https://meryamtest-001-site1.etempurl.com/api/cart/add`, null, {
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




  load() {

    this.isLoadingSearch = true;

    this.loading = true;
    this.svc.getComments(this.productId).subscribe(data => {
      this.comments = data.map(c => ({ ...c, showReplies: false }));
      this.loading = false;
      this.isLoadingSearch = false;
    });
    this.svc.getRatingStats(this.productId).subscribe(s => this.ratingStats = s);
  }

  // ── تقييم بالنجوم ─────────────────────────
  onRated(stars: number):any {
    this.ratingStats.userStars = stars;
    this.svc.submitRating(this.productId, stars).subscribe(() => {
      this.svc.getRatingStats(this.productId)
        .subscribe(s => this.ratingStats = s);
    });
  }

  // ── إضافة تعليق ───────────────────────────
  submitComment() {
    const text = this.newComment.trim();
    if (!text) return;
    this.svc.addComment(this.productId, text).subscribe(() => {
      this.newComment = '';
      this.load();
    });
  }

  // ── حذف تعليق ─────────────────────────────
  deleteComment(id: number) {
    if (!confirm('هل تريد حذف التعليق؟')) return;
    this.svc.deleteComment(id).subscribe(() => this.load());
  }

  // ── إضافة رد ──────────────────────────────
  submitReply(commentId: number) {
    const text = (this.replyText[commentId] || '').trim();
    if (!text) return;
    this.svc.addReply(commentId, text).subscribe(() => {
      this.replyText[commentId] = '';
      this.load();
    });
  }

  // ── تفاعل (Like / Dislike) ─────────────────
  react(commentId: number, isLike: boolean):any {
    if (!this.currentUserId) return;   // يجب تسجيل الدخول
    this.svc.react(commentId, isLike).subscribe(() => {
      const c = this.comments.find(x => x.id === commentId)!;
      // تحديث محلي بدون إعادة طلب
      if (c.userReaction === isLike) {
        // Toggle off
        isLike ? c.likesCount-- : c.dislikesCount--;
        c.userReaction = null;
      } else {
        if (c.userReaction !== null) {
          c.userReaction ? c.likesCount-- : c.dislikesCount--;
        }
        isLike ? c.likesCount++ : c.dislikesCount++;
        c.userReaction = isLike;
      }
    });
  }

  toggleReplies(c: CommentDto) {
    c.showReplies = !c.showReplies;
  }

  isOwner(userId: string) {
    return this.currentUserId && this.currentUserId === userId;
  }
}

