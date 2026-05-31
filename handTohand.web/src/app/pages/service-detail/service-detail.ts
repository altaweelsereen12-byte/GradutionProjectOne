// src/app/pages/service-detail/service-detail.component.ts
import { Component, OnInit, inject } from '@angular/core';
import { ActivatedRoute, Router, RouterModule } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { NzSpinModule } from 'ng-zorro-antd/spin';
import { NgxSliderModule } from '@angular-slider/ngx-slider';
import jwtDecode from 'jwt-decode';

import { ServiceCommentDto, ServiceOffering, ServiceRatingStatsDto, ServicesService } from '../../services/Services';

import { UserToken } from '../../model/register-model';
import { StartRating } from '../start-rating/start-rating';
import { ServiceCommentsService } from '../../services/service-comments.service';

@Component({
  selector: 'app-service-detail',
  standalone: true,
  imports: [
    RouterModule,
    FormsModule,
    NzSpinModule,
    HttpClientModule,
    CommonModule,
    NgxSliderModule,
    StartRating,
  ],
  providers: [ServicesService, ServiceCommentsService],
  styleUrl: './service-detail.scss',
  templateUrl: './service-detail.html',
})
export class ServiceDetail implements OnInit {
  // ── Service data ──────────────────────────────────────────────
  service: ServiceOffering | null = null;
  isLoadingSearch = true;
  adding = false;
  notes = '';
  successMessage = '';
  errorMessage = '';

  // ── Auth ─────────────────────────────────────────────────────
  private readonly tokenKey = 'jwtToken';
  currentUserId = '';
  currentUser = '';

  // ── Comments / Replies ────────────────────────────────────────
  comments: ServiceCommentDto[] = [];
  newComment = '';
  replyText: { [commentId: number]: string } = {};
  commentsLoading = false;

  // ── Ratings ───────────────────────────────────────────────────
  ratingStats: ServiceRatingStatsDto = {
    averageStars: 0,
    totalRatings: 0,
    userStars: 0,
  };

  // ── Injections ────────────────────────────────────────────────
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private servicesService = inject(ServicesService);
  private commentsSvc = inject(ServiceCommentsService);

  // ─────────────────────────────────────────────────────────────
  ngOnInit(): void {
    this.resolveUser();
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.servicesService.getById(id).subscribe({
      next: (data) => {
        this.service = data;
        this.isLoadingSearch = false;
        this.loadEngagement(id);
      },
      error: () => {
        this.isLoadingSearch = false;
      },
    });
  }

  // ── Auth helpers ─────────────────────────────────────────────
  private resolveUser(): void {
    const token = localStorage.getItem(this.tokenKey);
    if (!token) return;
    try {
      const decoded = jwtDecode<UserToken>(token);
      this.currentUserId = decoded.sub ?? '';
      this.currentUser = decoded.unique_name ?? '';
    } catch {
      /* ignore */
    }
  }

  isLoggedIn(): boolean {
    return !!this.currentUserId;
  }

  // ── Load comments + ratings ───────────────────────────────────
  loadEngagement(serviceId: number): void {
    this.commentsLoading = true;
    this.commentsSvc.getComments(serviceId).subscribe({
      next: (data) => {
        this.comments = data.map((c) => ({ ...c, showReplies: false }));
        this.commentsLoading = false;
      },
      error: () => {
        this.commentsLoading = false;
      },
    });
    this.commentsSvc.getRatingStats(serviceId).subscribe({
      next: (s) => (this.ratingStats = s),
    });
  }

  // ── Add to cart ───────────────────────────────────────────────
  addToCart(): void {
    if (!this.service) return;
    this.adding = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.servicesService
      .addToCart({ serviceOfferingId: this.service.id, notes: this.notes })
      .subscribe({
        next: () => {
          this.successMessage = 'Service added to cart successfully!';
          this.adding = false;
          this.notes = '';
        },
        error: (err) => {
          this.errorMessage = err.error?.message || 'Something went wrong';
          this.adding = false;
        },
      });
  }

  // ── Rating ────────────────────────────────────────────────────
  onRated(stars: number): void {
    if (!this.service) return;
    this.ratingStats.userStars = stars;
    this.commentsSvc.submitRating(this.service.id, stars).subscribe(() => {
      this.commentsSvc
        .getRatingStats(this.service!.id)
        .subscribe((s) => (this.ratingStats = s));
    });
  }

  // ── Comment CRUD ──────────────────────────────────────────────
  submitComment(): void {
    const text = this.newComment.trim();
    if (!text || !this.service) return;
    this.commentsSvc.addComment(this.service.id, text).subscribe(() => {
      this.newComment = '';
      this.loadEngagement(this.service!.id);
    });
  }

  deleteComment(id: number): void {
    if (!confirm('Delete this comment?')) return;
    this.commentsSvc.deleteComment(id).subscribe(() =>
      this.loadEngagement(this.service!.id)
    );
  }

  // ── Replies ───────────────────────────────────────────────────
  submitReply(commentId: number): void {
    const text = (this.replyText[commentId] || '').trim();
    if (!text) return;
    this.commentsSvc.addReply(commentId, text).subscribe(() => {
      this.replyText[commentId] = '';
      this.loadEngagement(this.service!.id);
    });
  }

  toggleReplies(comment: ServiceCommentDto): void {
    comment.showReplies = !comment.showReplies;
  }

  // ── Reactions ─────────────────────────────────────────────────
  react(commentId: number, isLike: boolean): void {
    if (!this.isLoggedIn()) return;

    // Optimistic local update
    const c = this.comments.find((x) => x.id === commentId);
    if (!c) return;

    this.commentsSvc.react(commentId, isLike).subscribe(() => {
      if (c.userReaction === isLike) {
        // toggle off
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

  // ── Ownership check ───────────────────────────────────────────
  isOwner(userId: string): boolean {
    return !!this.currentUserId && this.currentUserId === userId;
  }

  // ── Star display helper ───────────────────────────────────────
  starsArray(n: number): number[] {
    return Array.from({ length: 5 }, (_, i) => i + 1);
  }
}
