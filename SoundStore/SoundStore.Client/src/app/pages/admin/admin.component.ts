import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { OrderService } from '../../core/services/order.service';
import { Dashboard } from '../../models/dashboard.model';
import { Order } from '../../models/order.model';
import { FormsModule } from '@angular/forms';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-admin',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './admin.component.html',
  styleUrls: ['./admin.component.scss']
})
export class AdminComponent implements OnInit {
  private orderService = inject(OrderService);
  private toastr = inject(ToastrService);
  dashboard = signal<Dashboard | null>(null);
  loading = signal(true);

  ngOnInit(): void {
    this.orderService.getDashboard().subscribe(res => { this.dashboard.set(res.data); this.loading.set(false); });
  }

  updateStatus(orderId: number, event: Event): void {
    const status = (event.target as HTMLSelectElement).value;
    this.orderService.updateOrderStatus(orderId, status).subscribe(() => {
      this.toastr.success(`Order #${orderId} updated to ${status}`);
      this.orderService.getDashboard().subscribe(res => this.dashboard.set(res.data));
    });
  }

  getStatusClass(status: string): string {
    const map: Record<string, string> = { Pending: 'bg-warning', Processing: 'bg-info', Packed: 'bg-primary', Shipped: 'bg-info text-dark', Delivered: 'bg-success', Cancelled: 'bg-danger' };
    return map[status] || 'bg-secondary';
  }
}
