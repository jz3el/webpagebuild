import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';
import { CartItem, AddCartItemRequest } from '../../models/cart.model';
import { ApiResponse } from '../../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class CartService {
  private http = inject(HttpClient);
  private apiUrl = '/api/cart';

  private itemsSignal = signal<CartItem[]>([]);
  private countSignal = signal(0);

  items = this.itemsSignal.asReadonly();
  count = this.countSignal.asReadonly();
  subtotal = computed(() => this.itemsSignal().reduce((sum, item) => sum + item.subtotal, 0));

  loadCart(): Observable<ApiResponse<CartItem[]>> {
    return this.http.get<ApiResponse<CartItem[]>>(this.apiUrl).pipe(
      tap(res => {
        if (res.success) {
          this.itemsSignal.set(res.data);
          this.countSignal.set(res.data.reduce((sum, i) => sum + i.quantity, 0));
        }
      })
    );
  }

  loadCount(): Observable<ApiResponse<number>> {
    return this.http.get<ApiResponse<number>>(`${this.apiUrl}/count`).pipe(
      tap(res => { if (res.success) this.countSignal.set(res.data); })
    );
  }

  addToCart(dto: AddCartItemRequest): Observable<ApiResponse<CartItem>> {
    return this.http.post<ApiResponse<CartItem>>(this.apiUrl, dto).pipe(
      tap(() => this.loadCart().subscribe())
    );
  }

  updateQuantity(id: number, quantity: number): Observable<ApiResponse<CartItem>> {
    return this.http.put<ApiResponse<CartItem>>(`${this.apiUrl}/${id}`, quantity).pipe(
      tap(() => this.loadCart().subscribe())
    );
  }

  removeItem(id: number): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(`${this.apiUrl}/${id}`).pipe(
      tap(() => this.loadCart().subscribe())
    );
  }

  clearCart(): Observable<ApiResponse<void>> {
    return this.http.delete<ApiResponse<void>>(this.apiUrl).pipe(
      tap(() => { this.itemsSignal.set([]); this.countSignal.set(0); })
    );
  }
}
