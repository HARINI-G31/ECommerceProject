import { TestBed } from '@angular/core/testing';
import {
  HttpErrorResponse,
  provideHttpClient
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { API_BASE_URL } from '../../../core/services/api-url';
import {
  CategoryResponse,
  CreateCategoryRequest,
  UpdateCategoryRequest
} from '../models/category.model';
import { CategoryService } from './category.service';

describe('CategoryService', () => {
  let service: CategoryService;
  let httpTestingController: HttpTestingController;
  const apiUrl = `${API_BASE_URL}/Category`;

  const category: CategoryResponse = {
    categoryId: 7,
    categoryName: 'Books',
    description: 'Printed books',
    isActive: true,
    createdAt: '2026-01-01T00:00:00Z'
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(CategoryService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('gets all categories', () => {
    let response: CategoryResponse[] | undefined;
    service.getAll().subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush([category]);

    expect(response).toEqual([category]);
  });

  it('gets a category by id', () => {
    let response: CategoryResponse | undefined;
    service.getById(7).subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(`${apiUrl}/7`);
    expect(request.request.method).toBe('GET');
    request.flush(category);

    expect(response).toEqual(category);
  });

  it('creates a category with the request payload', () => {
    const payload: CreateCategoryRequest = {
      categoryName: 'Books',
      description: 'Printed books'
    };
    let response: CategoryResponse | undefined;
    service.create(payload).subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(apiUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(payload);
    request.flush(category);

    expect(response).toEqual(category);
  });

  it('updates a category with the request payload', () => {
    const payload: UpdateCategoryRequest = {
      categoryName: 'Books',
      description: 'Updated description',
      isActive: false
    };
    let response: CategoryResponse | undefined;
    service.update(7, payload).subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(`${apiUrl}/7`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(payload);
    request.flush(category);

    expect(response).toEqual(category);
  });

  it('deletes a category', () => {
    let completed = false;
    service.delete(7).subscribe({ complete: () => (completed = true) });

    const request = httpTestingController.expectOne(`${apiUrl}/7`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null);

    expect(completed).toBe(true);
  });

  it('propagates category API errors', () => {
    let errorResponse: HttpErrorResponse | undefined;
    service.getAll().subscribe({ error: (error) => (errorResponse = error) });

    const request = httpTestingController.expectOne(apiUrl);
    request.flush(
      { message: 'Server error' },
      { status: 500, statusText: 'Server Error' }
    );

    expect(errorResponse?.status).toBe(500);
  });
});
