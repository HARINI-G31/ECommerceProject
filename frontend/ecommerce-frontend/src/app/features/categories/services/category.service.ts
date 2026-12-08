
import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import {
  CategoryResponse,
  CreateCategoryRequest,
  UpdateCategoryRequest
} from '../models/category.model';

import { API_BASE_URL } from '../../../core/services/api-url';

@Injectable({
  providedIn: 'root'
})
export class CategoryService {

  private readonly apiUrl = `${API_BASE_URL}/Category`;

  constructor(private http: HttpClient) {}

  // GET ALL CATEGORIES
  getAll(): Observable<CategoryResponse[]> {
    return this.http.get<CategoryResponse[]>(this.apiUrl);
  }

  // GET CATEGORY BY ID
  getById(id: number): Observable<CategoryResponse> {
    return this.http.get<CategoryResponse>(`${this.apiUrl}/${id}`);
  }

  // CREATE CATEGORY
  create(request: CreateCategoryRequest): Observable<CategoryResponse> {
    return this.http.post<CategoryResponse>(this.apiUrl, request);
  }

  // UPDATE CATEGORY
  update(
    id: number,
    request: UpdateCategoryRequest
  ): Observable<CategoryResponse> {
    return this.http.put<CategoryResponse>(`${this.apiUrl}/${id}`, request);
  }

  // DELETE CATEGORY
  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.apiUrl}/${id}`);
  }
}
