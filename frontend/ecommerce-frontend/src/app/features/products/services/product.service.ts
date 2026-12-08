
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  ProductResponse,
  CreateProductRequest,
  UpdateProductRequest
} from '../models/product.model';

import { API_BASE_URL } from '../../../core/services/api-url';

@Injectable({
  providedIn: 'root'
})
export class ProductService {

  private readonly apiUrl = `${API_BASE_URL}/Product`;

  constructor(private http: HttpClient) {}

  // GET ALL PRODUCTS
  getAll(): Observable<ProductResponse[]> {
    return this.http.get<ProductResponse[]>(this.apiUrl);
  }

  // GET PRODUCT BY ID
  getById(id: number): Observable<ProductResponse> {
    return this.http.get<ProductResponse>(`${this.apiUrl}/${id}`);
  }

  // CREATE PRODUCT
  create(request: CreateProductRequest): Observable<ProductResponse> {
    return this.http.post<ProductResponse>(this.apiUrl, request);
  }

  // UPDATE PRODUCT
  update(
    id: number,
    request: UpdateProductRequest
  ): Observable<ProductResponse> {
    return this.http.put<ProductResponse>(`${this.apiUrl}/${id}`, request);
  }

  // DELETE PRODUCT
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
