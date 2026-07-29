import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { OrderService } from '../../core/services/order.service';
import { Order } from '../../models/order.model';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-orders',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './orders.component.html'
})
export class OrdersComponent implements OnInit {
  private orderService = inject(OrderService);
  private toastr = inject(ToastrService);
  orders = signal<Order[]>([]);
  loading = signal(true);

  ngOnInit(): void {
    this.orderService.getOrders().subscribe(res => { this.orders.set(res.data); this.loading.set(false); });
  }

  cancelOrder(id: number): void {
    this.orderService.cancelOrder(id).subscribe(() => {
      this.toastr.success('Order cancelled');
      this.orderService.getOrders().subscribe(res => this.orders.set(res.data));
    });
  }

  getStatusClass(status: string): string {
    const map: Record<string, string> = {
      Pending: 'bg-warning', Processing: 'bg-info', Packed: 'bg-primary',
      Shipped: 'bg-indigo', Delivered: 'bg-success', Cancelled: 'bg-danger'
    };
    return map[status] || 'bg-secondary';
  }
}
