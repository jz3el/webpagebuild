import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../core/services/product.service';
import { CartService } from '../../core/services/cart.service';
import { WishlistService } from '../../core/services/wishlist.service';
import { ReviewService } from '../../core/services/review.service';
import { AuthService } from '../../core/services/auth.service';
import { Product } from '../../models/product.model';
import { Review, ReviewSummary } from '../../models/review.model';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-product-detail',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './product-detail.component.html',
  styleUrls: ['./product-detail.component.scss']
})
export class ProductDetailComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private productService = inject(ProductService);
  private cartService = inject(CartService);
  private wishlistService = inject(WishlistService);
  private reviewService = inject(ReviewService);
  authService = inject(AuthService);
  private toastr = inject(ToastrService);

  product = signal<Product | null>(null);
  reviews = signal<Review[]>([]);
  reviewSummary = signal<ReviewSummary | null>(null);
  selectedImage = signal('');
  quantity = signal(1);
  loading = signal(true);
  isInWishlist = signal(false);

  newReview = { rating: 5, title: '', comment: '' };

  ngOnInit(): void {
    const id = +this.route.snapshot.paramMap.get('id')!;
    this.productService.getProduct(id).subscribe(res => {
      this.product.set(res.data);
      if (res.data.images.length) this.selectedImage.set(res.data.images[0].url);
      this.loading.set(false);
    });
    this.reviewService.getProductReviews(id).subscribe(res => this.reviews.set(res.data));
    this.reviewService.getReviewSummary(id).subscribe(res => this.reviewSummary.set(res.data));
    if (this.authService.isLoggedIn()) {
      this.wishlistService.isInWishlist(id).subscribe(res => this.isInWishlist.set(res.data));
    }
  }

  selectImage(url: string): void { this.selectedImage.set(url); }

  addToCart(): void {
    if (!this.authService.isLoggedIn()) { this.router.navigate(['/login']); return; }
    this.cartService.addToCart({ productId: this.product()!.id, quantity: this.quantity() }).subscribe(() => {
      this.toastr.success('Added to cart!');
    });
  }

  toggleWishlist(): void {
    if (!this.authService.isLoggedIn()) { this.router.navigate(['/login']); return; }
    if (this.isInWishlist()) {
      this.wishlistService.removeFromWishlist(this.product()!.id).subscribe(() => {
        this.isInWishlist.set(false);
        this.toastr.success('Removed from wishlist');
      });
    } else {
      this.wishlistService.addToWishlist(this.product()!.id).subscribe(() => {
        this.isInWishlist.set(true);
        this.toastr.success('Added to wishlist!');
      });
    }
  }

  buyNow(): void {
    this.addToCart();
    this.router.navigate(['/cart']);
  }

  submitReview(): void {
    if (!this.authService.isLoggedIn()) { this.router.navigate(['/login']); return; }
    this.reviewService.addReview({ productId: this.product()!.id, ...this.newReview }).subscribe(() => {
      this.toastr.success('Review submitted!');
      this.newReview = { rating: 5, title: '', comment: '' };
      const id = this.product()!.id;
      this.reviewService.getProductReviews(id).subscribe(res => this.reviews.set(res.data));
      this.reviewService.getReviewSummary(id).subscribe(res => this.reviewSummary.set(res.data));
    });
  }

  incrementQty(): void { this.quantity.update(v => v + 1); }
  decrementQty(): void { this.quantity.update(v => Math.max(1, v - 1)); }

  getDiscount(): number | null {
    const p = this.product();
    if (p?.compareAtPrice && p.compareAtPrice > p.price) {
      return Math.round((1 - p.price / p.compareAtPrice) * 100);
    }
    return null;
  }

  getStars(rating: number): number[] {
    return Array(5).fill(0).map((_, i) => i < Math.round(rating) ? 1 : 0);
  }

  getRatingPercent(star: number): number {
    const s = this.reviewSummary();
    if (!s || s.totalReviews === 0) return 0;
    return ((s.ratingDistribution[star] || 0) / s.totalReviews) * 100;
  }

  get stockStatus(): string {
    const p = this.product();
    if (!p) return '';
    if (p.stockQuantity > 10) return 'In Stock';
    if (p.stockQuantity > 0) return `Only ${p.stockQuantity} left`;
    return 'Out of Stock';
  }
}
