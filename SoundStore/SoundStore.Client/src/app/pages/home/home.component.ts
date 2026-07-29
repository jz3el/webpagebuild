import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { ProductService } from '../../core/services/product.service';
import { Product, Category } from '../../models/product.model';

@Component({
  selector: 'app-home',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './home.component.html',
  styleUrls: ['./home.component.scss']
})
export class HomeComponent implements OnInit {
  private productService = inject(ProductService);

  featuredProducts = signal<Product[]>([]);
  recentProducts = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.productService.getFeatured().subscribe(res => this.featuredProducts.set(res.data));
    this.productService.getRecent(8).subscribe(res => this.recentProducts.set(res.data));
    this.productService.getCategories().subscribe(res => { this.categories.set(res.data); this.loading.set(false); });
  }

  getDiscount(p: Product): number | null {
    if (p.compareAtPrice && p.compareAtPrice > p.price) {
      return Math.round((1 - p.price / p.compareAtPrice) * 100);
    }
    return null;
  }

  getStars(rating: number): number[] {
    return Array(5).fill(0).map((_, i) => i < Math.round(rating) ? 1 : 0);
  }
}
