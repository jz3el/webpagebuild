import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, ActivatedRoute } from '@angular/router';
import { OrderService } from '../../core/services/order.service';
import { Order } from '../../models/order.model';

@Component({
  selector: 'app-order-detail',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      @if (order()) {
        @let o = order()!;
        <nav class="mb-3"><ol class="breadcrumb"><li class="breadcrumb-item"><a routerLink="/">Home</a></li><li class="breadcrumb-item"><a routerLink="/orders">Orders</a></li><li class="breadcrumb-item active">{{ o.orderNumber }}</li></ol></nav>
        <div class="row g-4">
          <div class="col-lg-8">
            <div class="card border-0 shadow-sm p-4 mb-3" style="border-radius: var(--radius);">
              <div class="d-flex justify-content-between align-items-center mb-3">
                <h5 class="fw-bold mb-0">{{ o.orderNumber }}</h5>
                <span class="badge" [class.bg-success]="o.status==='Delivered'" [class.bg-warning]="o.status==='Pending'" [class.bg-info]="o.status==='Processing'||o.status==='Shipped'" [class.bg-danger]="o.status==='Cancelled'">{{ o.status }}</span>
              </div>
              <small class="text-muted">Placed on {{ o.createdAt | date:'fullDate' }}</small>
              <hr>
              @for (item of o.items; track item.id) {
                <div class="d-flex gap-3 mb-3 pb-3 border-bottom">
                  <img [src]="item.productImage" style="width: 64px; height: 64px; object-fit: contain; border-radius: 8px; background: var(--bg);">
                  <div class="flex-grow-1"><h6 class="mb-0">{{ item.productName }}</h6><small class="text-muted">Qty: {{ item.quantity }} x \${{ item.unitPrice | number:'1.2-2' }}</small></div>
                  <span class="fw-bold">\${{ item.totalPrice | number:'1.2-2' }}</span>
                </div>
              }
            </div>
          </div>
          <div class="col-lg-4">
            <div class="card border-0 shadow-sm p-3 mb-3" style="border-radius: var(--radius);">
              <h6 class="fw-bold mb-2">Shipping Address</h6>
              <p style="font-size: 0.85rem;" class="mb-0">{{ o.shippingAddress.fullName }}<br>{{ o.shippingAddress.streetAddress }}<br>{{ o.shippingAddress.city }}, {{ o.shippingAddress.state }} {{ o.shippingAddress.zipCode }}</p>
            </div>
            <div class="card border-0 shadow-sm p-3" style="border-radius: var(--radius);">
              <h6 class="fw-bold mb-3">Order Summary</h6>
              <div class="d-flex justify-content-between mb-1"><span class="text-muted">Subtotal</span><span>\${{ o.subtotal | number:'1.2-2' }}</span></div>
              <div class="d-flex justify-content-between mb-1"><span class="text-muted">Shipping</span><span>\${{ o.shippingCost | number:'1.2-2' }}</span></div>
              <div class="d-flex justify-content-between mb-1"><span class="text-muted">Tax</span><span>\${{ o.tax | number:'1.2-2' }}</span></div>
              <hr>
              <div class="d-flex justify-content-between fw-bold"><span>Total</span><span style="font-size: 1.25rem;">\${{ o.total | number:'1.2-2' }}</span></div>
            </div>
          </div>
        </div>
      } @else {
        <div class="text-center py-5"><div class="spinner-border" style="color: var(--accent);"></div></div>
      }
    </div>
  `,
  styles: [`:host { display: block; }`]
})
export class OrderDetailComponent implements OnInit {
  private orderService = inject(OrderService);
  private route = inject(ActivatedRoute);
  order = signal<Order | null>(null);

  ngOnInit(): void {
    const id = +this.route.snapshot.paramMap.get('id')!;
    this.orderService.getOrder(id).subscribe(res => this.order.set(res.data));
  }
}
