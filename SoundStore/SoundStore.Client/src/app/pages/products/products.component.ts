import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute, Router } from '@angular/router';
import { FormsModule } from '@angular/forms';
import { ProductService } from '../../core/services/product.service';
import { Product, ProductFilter, PaginatedResult, Category, Brand } from '../../models/product.model';
import { CartService } from '../../core/services/cart.service';
import { AuthService } from '../../core/services/auth.service';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, RouterLink, FormsModule],
  templateUrl: './products.component.html',
  styleUrls: ['./products.component.scss']
})
export class ProductsComponent implements OnInit {
  private productService = inject(ProductService);
  private cartService = inject(CartService);
  private authService = inject(AuthService);
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private toastr = inject(ToastrService);

  products = signal<Product[]>([]);
  categories = signal<Category[]>([]);
  brands = signal<Brand[]>([]);
  pagination = signal<PaginatedResult<Product> | null>(null);
  loading = signal(true);

  filter: ProductFilter = { page: 1, pageSize: 12, sortBy: 'newest' };
  searchTerm = signal('');

  ngOnInit(): void {
    this.productService.getCategories().subscribe(res => this.categories.set(res.data));
    this.productService.getBrands().subscribe(res => this.brands.set(res.data));
    this.route.queryParams.subscribe(params => {
      if (params['search']) { this.filter.search = params['search']; this.searchTerm.set(params['search']); }
      if (params['categoryId']) this.filter.categoryId = +params['categoryId'];
      if (params['brandId']) this.filter.brandId = +params['brandId'];
      if (params['sortBy']) this.filter.sortBy = params['sortBy'];
      this.loadProducts();
    });
  }

  loadProducts(): void {
    this.loading.set(true);
    this.productService.getProducts(this.filter).subscribe(res => {
      this.products.set(res.data.items);
      this.pagination.set(res.data);
      this.loading.set(false);
    });
  }

  applyFilter(): void {
    this.filter.page = 1;
    if (this.searchTerm()) this.filter.search = this.searchTerm();
    this.loadProducts();
    this.updateQueryParams();
  }

  setCategory(id: number | undefined): void {
    this.filter.categoryId = id;
    this.filter.page = 1;
    this.loadProducts();
    this.updateQueryParams();
  }

  setBrand(id: number | undefined): void {
    this.filter.brandId = id;
    this.filter.page = 1;
    this.loadProducts();
    this.updateQueryParams();
  }

  setSort(sort: string): void {
    this.filter.sortBy = sort;
    this.filter.page = 1;
    this.loadProducts();
  }

  goToPage(page: number): void {
    this.filter.page = page;
    this.loadProducts();
    window.scrollTo({ top: 0, behavior: 'smooth' });
  }

  addToCart(product: Product, event: Event): void {
    event.stopPropagation();
    if (!this.authService.isLoggedIn()) {
      this.router.navigate(['/login']);
      return;
    }
    this.cartService.addToCart({ productId: product.id, quantity: 1 }).subscribe(() => {
      this.toastr.success('Added to cart!');
    });
  }

  getStars(rating: number): number[] {
    return Array(5).fill(0).map((_, i) => i < Math.round(rating) ? 1 : 0);
  }

  getDiscount(p: Product): number | null {
    if (p.compareAtPrice && p.compareAtPrice > p.price) {
      return Math.round((1 - p.price / p.compareAtPrice) * 100);
    }
    return null;
  }

  min(a: number, b: number): number { return Math.min(a, b); }

  clearFilters(): void {
    this.filter = { page: 1, pageSize: 12, sortBy: 'newest' };
    this.searchTerm.set('');
    this.loadProducts();
    this.updateQueryParams();
  }

  get pages(): number[] {
    if (!this.pagination()) return [];
    return Array.from({length: this.pagination()!.totalPages}, (_, i) => i + 1);
  }

  private updateQueryParams(): void {
    const params: any = {};
    if (this.filter.search) params['search'] = this.filter.search;
    if (this.filter.categoryId) params['categoryId'] = this.filter.categoryId;
    if (this.filter.brandId) params['brandId'] = this.filter.brandId;
    this.router.navigate([], { queryParams: params, replaceUrl: true });
  }
}
