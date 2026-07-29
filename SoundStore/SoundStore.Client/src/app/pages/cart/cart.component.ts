import { Component, inject, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink, Router } from '@angular/router';
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.component.html'
})
export class CartComponent implements OnInit {
  cartService = inject(CartService);
  private router = inject(Router);

  ngOnInit(): void {
    this.cartService.loadCart().subscribe();
  }

  updateQuantity(id: number, quantity: number): void {
    if (quantity > 0) this.cartService.updateQuantity(id, quantity).subscribe();
  }

  removeItem(id: number): void {
    this.cartService.removeItem(id).subscribe();
  }

  clearCart(): void {
    this.cartService.clearCart().subscribe();
  }

  proceedToCheckout(): void {
    this.router.navigate(['/checkout']);
  }
}
