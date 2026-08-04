import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { Order, CreateOrderRequest, Address } from '../../models/order.model';
import { ApiResponse } from '../../models/api-response.model';
import { Dashboard } from '../../models/dashboard.model';
import { PaginatedResult } from '../../models/product.model';

@Injectable({ providedIn: 'root' })
export class OrderService {
  private http = inject(HttpClient);
  private apiUrl = '/api';

  getOrders(): Observable<ApiResponse<Order[]>> {
    return this.http.get<ApiResponse<Order[]>>(`${this.apiUrl}/orders`);
  }

  getOrder(id: number): Observable<ApiResponse<Order>> {
    return this.http.get<ApiResponse<Order>>(`${this.apiUrl}/orders/${id}`);
  }

  createOrder(dto: CreateOrderRequest): Observable<ApiResponse<Order>> {
    return this.http.post<ApiResponse<Order>>(`${this.apiUrl}/orders`, dto);
  }

  cancelOrder(id: number): Observable<ApiResponse<Order>> {
    return this.http.post<ApiResponse<Order>>(`${this.apiUrl}/orders/${id}/cancel`, {});
  }

  getAddresses(): Observable<ApiResponse<Address[]>> {
    return this.http.get<ApiResponse<Address[]>>(`${this.apiUrl}/address`);
  }

  addAddress(dto: Address): Observable<ApiResponse<Address>> {
    return this.http.post<ApiResponse<Address>>(`${this.apiUrl}/address`, dto);
  }

  getDashboard(): Observable<ApiResponse<Dashboard>> {
    return this.http.get<ApiResponse<Dashboard>>(`${this.apiUrl}/admin/dashboard`);
  }

  getAllOrders(page = 1, pageSize = 20): Observable<ApiResponse<PaginatedResult<Order>>> {
    return this.http.get<ApiResponse<PaginatedResult<Order>>>(`${this.apiUrl}/orders/admin/all`, {
      params: { page, pageSize }
    });
  }

  updateOrderStatus(id: number, status: string): Observable<ApiResponse<Order>> {
    return this.http.put<ApiResponse<Order>>(`${this.apiUrl}/orders/admin/${id}/status`, { status });
  }
}
