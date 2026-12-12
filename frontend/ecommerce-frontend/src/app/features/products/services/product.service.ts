
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  ProductResponse,
  CreateProductRequest,
  UpdateProductRequest,
  ProductSearchRequest,
  ProductSearchResponse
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

  search(request: ProductSearchRequest): Observable<ProductSearchResponse> {
    const params: Record<string, string> = {
      sortBy: request.sortBy,
      sortOrder: request.sortOrder,
      pageNumber: request.pageNumber.toString(),
      pageSize: request.pageSize.toString()
    };

    if (request.searchTerm?.trim()) {
      params['searchTerm'] = request.searchTerm.trim();
    }
    if (request.categoryId) {
      params['categoryId'] = request.categoryId.toString();
    }
    if (request.minPrice !== undefined) {
      params['minPrice'] = request.minPrice.toString();
    }
    if (request.maxPrice !== undefined) {
      params['maxPrice'] = request.maxPrice.toString();
    }

    return this.http.get<ProductSearchResponse>(`${this.apiUrl}/search`, { params });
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
