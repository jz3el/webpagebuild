import { Injectable, inject, signal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, shareReplay, tap } from 'rxjs';
import { ApiResponse } from '../../models/api-response.model';
import { StoreConfig } from '../../models/app-config.model';

@Injectable({ providedIn: 'root' })
export class ConfigService {
  private http = inject(HttpClient);
  private apiUrl = '/api/config';

  private configSignal = signal<StoreConfig | null>(null);
  private cache$: Observable<ApiResponse<StoreConfig>> | null = null;

  config = this.configSignal.asReadonly();

  load(): Observable<ApiResponse<StoreConfig>> {
    if (!this.cache$) {
      this.cache$ = this.http.get<ApiResponse<StoreConfig>>(this.apiUrl).pipe(
        tap(res => {
          if (res.success) {
            this.configSignal.set(res.data);
          }
        }),
        shareReplay(1)
      );
    }
    return this.cache$;
  }
}
