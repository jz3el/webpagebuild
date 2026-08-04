import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { AuthResponse, LoginRequest, RegisterRequest } from '../../models/user.model';
import { ApiResponse } from '../../models/api-response.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private http = inject(HttpClient);
  private router = inject(Router);
  private apiUrl = '/api/auth';

  private tokenSignal = signal<string | null>(this.getStoredToken());
  private rolesSignal = signal<string[]>(this.getStoredRoles());
  private userNameSignal = signal<string | null>(this.getStoredName());
  private refreshTokenSignal = signal<string | null>(this.getStoredRefreshToken());

  token = this.tokenSignal.asReadonly();
  roles = this.rolesSignal.asReadonly();
  userName = this.userNameSignal.asReadonly();
  refreshToken = this.refreshTokenSignal.asReadonly();
  isAdmin = computed(() => this.rolesSignal().includes('Admin'));
  isLoggedIn = computed(() => !!this.tokenSignal());

  private getStoredToken(): string | null {
    return localStorage.getItem('token');
  }

  private getStoredRefreshToken(): string | null {
    return localStorage.getItem('refreshToken');
  }

  private getStoredRoles(): string[] {
    try {
      const roles = JSON.parse(localStorage.getItem('roles') || '[]');
      return Array.isArray(roles) ? roles : [];
    } catch { return []; }
  }

  private getStoredName(): string | null {
    return localStorage.getItem('userName');
  }

  login(dto: LoginRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/login`, dto).pipe(
      tap(res => {
        if (res.success) {
          this.setSession(res.data);
        }
      })
    );
  }

  register(dto: RegisterRequest): Observable<ApiResponse<AuthResponse>> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/register`, dto).pipe(
      tap(res => {
        if (res.success) {
          this.setSession(res.data);
        }
      })
    );
  }

  logout(): void {
    localStorage.removeItem('token');
    localStorage.removeItem('refreshToken');
    localStorage.removeItem('roles');
    localStorage.removeItem('userName');
    this.tokenSignal.set(null);
    this.rolesSignal.set([]);
    this.userNameSignal.set(null);
    this.refreshTokenSignal.set(null);
    this.router.navigate(['/']);
  }

  refreshSession(token: string, refreshToken: string): Observable<ApiResponse<AuthResponse>> {
    return this.http.post<ApiResponse<AuthResponse>>(`${this.apiUrl}/refresh`, {
      accessToken: token,
      refreshToken: refreshToken
    }).pipe(
      tap(res => {
        if (res.success) {
          this.setSession(res.data);
        }
      })
    );
  }

  private setSession(data: AuthResponse): void {
    localStorage.setItem('token', data.token);
    localStorage.setItem('refreshToken', data.refreshToken);
    localStorage.setItem('roles', JSON.stringify(data.roles));
    localStorage.setItem('userName', data.fullName);
    this.tokenSignal.set(data.token);
    this.refreshTokenSignal.set(data.refreshToken);
    this.rolesSignal.set(data.roles);
    this.userNameSignal.set(data.fullName);
  }
}
