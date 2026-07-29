import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { WishlistService, WishlistItem } from '../../core/services/wishlist.service';
import { CartService } from '../../core/services/cart.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-wishlist',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './wishlist.component.html'
})
export class WishlistComponent implements OnInit {
  private wishlistService = inject(WishlistService);
  private cartService = inject(CartService);
  private toastr = inject(ToastrService);
  private router = inject(Router);

  items = signal<WishlistItem[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.wishlistService.loadWishlist().subscribe(res => {
      this.items.set(res.data);
      this.loading.set(false);
    });
  }

  remove(id: number): void {
    this.wishlistService.removeFromWishlist(id).subscribe();
  }

  addToCart(productId: number): void {
    this.cartService.addToCart({ productId, quantity: 1 }).subscribe(() => {
      this.toastr.success('Added to cart!');
    });
  }

  viewProduct(id: number): void {
    this.router.navigate(['/products', id]);
  }
}
