import { Component, inject, signal, HostListener } from '@angular/core';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { AuthService } from '../../core/services/auth.service';
import { CartService } from '../../core/services/cart.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive, FormsModule],
  templateUrl: './navbar.component.html',
  styleUrls: ['./navbar.component.scss']
})
export class NavbarComponent {
  authService = inject(AuthService);
  cartService = inject(CartService);
  private router = inject(Router);

  searchQuery = signal('');
  isMenuOpen = signal(false);
  isDarkMode = signal(false);

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent) {
    const target = event.target as HTMLElement;
    if (!target.closest('.navbar-menu') && this.isMenuOpen()) {
      this.isMenuOpen.set(false);
    }
  }

  toggleMenu(): void {
    this.isMenuOpen.update(v => !v);
  }

  closeMenu(): void {
    this.isMenuOpen.set(false);
  }

  search(): void {
    if (this.searchQuery().trim()) {
      this.router.navigate(['/products'], { queryParams: { search: this.searchQuery().trim() } });
      this.isMenuOpen.set(false);
    }
  }

  toggleDarkMode(): void {
    this.isDarkMode.update(v => {
      const newValue = !v;
      document.body.classList.toggle('dark', newValue);
      return newValue;
    });
  }

  logout(): void {
    this.authService.logout();
    this.isMenuOpen.set(false);
  }

  get cartCount(): number {
    return this.cartService.count();
  }
}
