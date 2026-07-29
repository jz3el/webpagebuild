import { Component, inject, OnInit, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CartService } from '../../core/services/cart.service';
import { OrderService } from '../../core/services/order.service';
import { Address } from '../../models/order.model';
import { ToastrService } from 'ngx-toastr';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './checkout.component.html'
})
export class CheckoutComponent implements OnInit {
  cartService = inject(CartService);
  private orderService = inject(OrderService);
  private toastr = inject(ToastrService);
  private router = inject(Router);

  addresses = signal<Address[]>([]);
  selectedShipping = signal<number | null>(null);
  selectedBilling = signal<number | null>(null);
  notes = signal('');
  showAddressForm = signal(false);
  submitting = signal(false);

  newAddress: Address = { id: 0, fullName: '', phoneNumber: '', streetAddress: '', city: '', state: '', zipCode: '', country: 'US', isDefault: false, type: 'Shipping' };

  ngOnInit(): void {
    this.cartService.loadCart().subscribe();
    this.orderService.getAddresses().subscribe(res => {
      this.addresses.set(res.data);
      const defaultAddr = res.data.find(a => a.isDefault);
      if (defaultAddr) {
        this.selectedShipping.set(defaultAddr.id);
        this.selectedBilling.set(defaultAddr.id);
      }
    });
  }

  get shipping(): number { return this.cartService.subtotal() > 100 ? 0 : 9.99; }
  get tax(): number { return this.cartService.subtotal() * 0.08; }
  get total(): number { return this.cartService.subtotal() + this.shipping + this.tax; }

  addAddress(): void {
    this.orderService.addAddress(this.newAddress).subscribe(res => {
      this.addresses.update(list => [...list, res.data]);
      this.selectedShipping.set(res.data.id);
      this.selectedBilling.set(res.data.id);
      this.showAddressForm.set(false);
      this.toastr.success('Address added!');
    });
  }

  placeOrder(): void {
    if (!this.selectedShipping() || !this.selectedBilling()) {
      this.toastr.warning('Please select addresses');
      return;
    }
    this.submitting.set(true);
    this.orderService.createOrder({
      shippingAddressId: this.selectedShipping()!,
      billingAddressId: this.selectedBilling()!,
      notes: this.notes()
    }).subscribe({
      next: (res) => {
        this.toastr.success('Order placed successfully!');
        this.router.navigate(['/orders', res.data.id]);
      },
      error: () => this.submitting.set(false)
    });
  }
}
