
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { HttpClient, HttpClientModule } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { debounceTime, distinctUntilChanged, Subject } from 'rxjs';






// ── DTOs ──────────────────────────────────────────────────────────
export interface GlobalSearchItem {
  id: number;
  type: 'product' | 'service';
  title: string;
  description?: string;
  price: number;
  category?: string;
  imageBase64?: string;
  imageUrl?: string;
}

export interface GlobalSearchResult {
  query: string;
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  items: GlobalSearchItem[];
}

// ─────────────────────────────────────────────────────────────────

@Component({
  selector: 'app-search-results',
  imports: [CommonModule, RouterModule, FormsModule, NzSpinModule, HttpClientModule],
  templateUrl: './search-results.html',
  styleUrl: './search-results.scss'
})
export class SearchResults implements OnInit {

  private http = inject(HttpClient);
  private route = inject(ActivatedRoute);
  private router = inject(Router);

  readonly BASE_URL = 'https://meryamtest-001-site1.atempurl.com/api/GlobalSearch';

  // ── State ──────────────────────────────────────────────────────
  query = '';
  activeType = 'all';          // 'all' | 'product' | 'service'
  page = 1;
  pageSize = 12;

  result: GlobalSearchResult = {
    query: '', totalCount: 0, page: 1,
    pageSize: 12, totalPages: 1, items: []
  };

  isLoading = false;
  searched = false;          // هل تم البحث مرة واحدة على الأقل

  // ── live search (debounce) ─────────────────────────────────────
  private searchSubject = new Subject<string>();

  ngOnInit(): void {
    // قراءة query من URL  (?q=...)
    this.route.queryParams.subscribe(params => {
      this.query = params['q'] ?? '';
      this.activeType = params['type'] ?? 'all';
      this.page = parseInt(params['page'] ?? '1', 10);
      if (this.query) this.search();
    });

    // debounce للـ live search من navbar
    this.searchSubject.pipe(
      debounceTime(400),
      distinctUntilChanged()
    ).subscribe(q => {
      this.query = q;
      this.page = 1;
      this.updateUrl();
      this.search();
    });
  }

  // ── called by navbar input ─────────────────────────────────────
  onQueryChange(value: string) {
    this.searchSubject.next(value);
  }

  // ── tab filter ────────────────────────────────────────────────
  setType(type: string) {
    this.activeType = type;
    this.page = 1;
    this.updateUrl();
  }

  get filteredItems(): GlobalSearchItem[] {
    if (this.activeType === 'all') return this.result.items;
    return this.result.items.filter(i => i.type === this.activeType);
  }

  get productCount() { return this.result.items.filter(i => i.type === 'product').length; }
  get serviceCount() { return this.result.items.filter(i => i.type === 'service').length; }

  // ── pagination ────────────────────────────────────────────────
  changePage(p: number) {
    if (p < 1 || p > this.result.totalPages) return;
    this.page = p;
    this.updateUrl();
    this.search();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  get pages(): number[] {
    return Array.from({ length: this.result.totalPages }, (_, i) => i + 1);
  }

  // ── core search ───────────────────────────────────────────────
  search() {
    if (!this.query.trim()) return;
    this.isLoading = true;
    this.searched = true;

    const params = {
      query: this.query.trim(),
      page: this.page,
      pageSize: this.pageSize
    };

    this.http.get<GlobalSearchResult>(this.BASE_URL, { params }).subscribe({
      next: res => {
        this.result = res;
        this.isLoading = false;
      },
      error: () => {
        this.isLoading = false;
      }
    });
  }

  // ── helpers ───────────────────────────────────────────────────
  updateUrl() {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { q: this.query, type: this.activeType, page: this.page },
      queryParamsHandling: 'merge'
    });
  }

  getImageSrc(item: GlobalSearchItem): string {
    if (item.imageBase64) {
      let prefix = 'data:image/png';
      if (item.imageBase64.startsWith('/9j/')) prefix = 'data:image/jpeg';
      else if (item.imageBase64.startsWith('UklGR')) prefix = 'data:image/webp';
      return `${prefix};base64,${item.imageBase64}`;
    }
    if (item.imageUrl) return item.imageUrl;
    return 'assets/images/placeholder.png';
  }

  getDetailRoute(item: GlobalSearchItem): string[] {
    return item.type === 'product'
      ? ['/productDetails', item.id.toString()]
      : ['/service', item.id.toString()];
  }
}
