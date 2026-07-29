import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './register.component.html'
})
export class RegisterComponent {
  private authService = inject(AuthService);
  private router = inject(Router);

  firstName = ''; lastName = ''; email = ''; password = ''; confirmPassword = '';
  error = ''; loading = false;

  register(): void {
    if (this.password !== this.confirmPassword) { this.error = 'Passwords do not match'; return; }
    this.loading = true; this.error = '';
    this.authService.register({ firstName: this.firstName, lastName: this.lastName, email: this.email, password: this.password, confirmPassword: this.confirmPassword }).subscribe({
      next: () => this.router.navigate(['/']),
      error: (err) => { this.error = err.error?.message || 'Registration failed'; this.loading = false; }
    });
  }
}
