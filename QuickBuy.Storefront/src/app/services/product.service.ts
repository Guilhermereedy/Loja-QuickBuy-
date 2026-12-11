import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable, switchMap, throwError } from 'rxjs';
import { Product } from '../models/product.model';

interface RuntimeConfig {
  apiBaseUrl: string;
}

@Injectable({ providedIn: 'root' })
export class ProductService {
  private readonly http = inject(HttpClient);

  getProducts(): Observable<Product[]> {
    return this.http.get<RuntimeConfig>('/runtime-config.json').pipe(
      switchMap(config => {
        const apiBaseUrl = config.apiBaseUrl.trim().replace(/\/+$/, '');
        if (!apiBaseUrl) {
          return throwError(() => new Error('API_BASE_URL não foi configurada.'));
        }

        return this.http.get<Product[]>(`${apiBaseUrl}/api/Produto`);
      })
    );
  }
}
