import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-profile',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <div class="row justify-content-center">
        <div class="col-md-8 col-lg-6">
          <div class="card border-0 shadow-sm p-4" style="border-radius: var(--radius);">
            <div class="text-center mb-4">
              <div class="mx-auto rounded-circle d-flex align-items-center justify-content-center mb-3"
                   style="width: 80px; height: 80px; background: color-mix(in srgb, var(--accent) 15%, transparent); font-size: 2rem; color: var(--accent);">
                {{ authService.userName()?.charAt(0) || 'U' }}
              </div>
              <h4 class="fw-bold">{{ authService.userName() }}</h4>
              <p class="text-muted">{{ authService.roles().join(', ') }}</p>
            </div>
            <div class="d-grid gap-2">
              <a routerLink="/orders" class="btn btn-outline-custom text-start"><i class="bi bi-box-seam me-2"></i>My Orders</a>
              <a routerLink="/wishlist" class="btn btn-outline-custom text-start"><i class="bi bi-heart me-2"></i>My Wishlist</a>
              @if (authService.isAdmin()) {
                <a routerLink="/admin" class="btn btn-outline-custom text-start"><i class="bi bi-speedometer2 me-2"></i>Admin Dashboard</a>
              }
              <button class="btn btn-outline-danger text-start mt-3" (click)="authService.logout()"><i class="bi bi-box-arrow-right me-2"></i>Sign Out</button>
            </div>
          </div>
        </div>
      </div>
    </div>
  `,
  styles: [`:host { display: block; }`]
})
export class ProfileComponent {
  authService = inject(AuthService);
}
