import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { ApiResponse } from '../../models/api-response.model';

export interface WishlistItem {
  id: number;
  productId: number;
  productName: string;
  productImage: string;
  price: number;
  isActive: boolean;
}

@Injectable({ providedIn: 'root' })
export class WishlistService {
  private http = inject(HttpClient);
  private apiUrl = '/api/wishlist';

  private itemsSignal = signal<WishlistItem[]>([]);
  items = this.itemsSignal.asReadonly();
  private wishlistIdsSignal = signal<Set<number>>(new Set());
  wishlistIds = this.wishlistIdsSignal.asReadonly();

  loadWishlist(): Observable<ApiResponse<WishlistItem[]>> {
    return this.http.get<ApiResponse<WishlistItem[]>>(this.apiUrl).pipe(
      tap(res => {
        if (res.success) {
          this.itemsSignal.set(res.data);
          this.wishlistIdsSignal.set(new Set(res.data.map(i => i.productId)));
        }
      })
    );
  }

  addToWishlist(productId: number): Observable<ApiResponse<WishlistItem>> {
    return this.http.post<ApiResponse<WishlistItem>>(`${this.apiUrl}/${productId}`, {}).pipe(
      tap(() => {
        this.wishlistIdsSignal.update(ids => { const s = new Set(ids); s.add(productId); return s; });
      })
    );
  }

  removeFromWishlist(productId: number): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${productId}`).pipe(
      tap(() => {
        this.wishlistIdsSignal.update(ids => { const s = new Set(ids); s.delete(productId); return s; });
        this.itemsSignal.update(items => items.filter(i => i.productId !== productId));
      })
    );
  }

  isInWishlist(productId: number): Observable<ApiResponse<boolean>> {
    return this.http.get<ApiResponse<boolean>>(`${this.apiUrl}/check/${productId}`);
  }
}
