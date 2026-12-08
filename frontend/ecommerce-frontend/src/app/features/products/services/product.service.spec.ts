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
  CreateProductRequest,
  ProductResponse,
  UpdateProductRequest
} from '../models/product.model';
import { ProductService } from './product.service';

describe('ProductService', () => {
  let service: ProductService;
  let httpTestingController: HttpTestingController;
  const apiUrl = `${API_BASE_URL}/Product`;

  const product: ProductResponse = {
    productId: 12,
    productCode: 'BK-001',
    categoryId: 7,
    categoryName: 'Books',
    productName: 'Angular Guide',
    sku: 'ANG-001',
    description: 'A frontend guide',
    price: 1234.5,
    isActive: true,
    createdAt: '2026-01-01T00:00:00Z',
    updatedAt: null
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting()
      ]
    });

    service = TestBed.inject(ProductService);
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('gets all products', () => {
    let response: ProductResponse[] | undefined;
    service.getAll().subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(apiUrl);
    expect(request.request.method).toBe('GET');
    request.flush([product]);

    expect(response).toEqual([product]);
  });

  it('gets a product by id', () => {
    let response: ProductResponse | undefined;
    service.getById(12).subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(`${apiUrl}/12`);
    expect(request.request.method).toBe('GET');
    request.flush(product);

    expect(response).toEqual(product);
  });

  it('creates a product with the request payload', () => {
    const payload: CreateProductRequest = {
      productCode: 'BK-001',
      categoryId: 7,
      productName: 'Angular Guide',
      sku: 'ANG-001',
      description: 'A frontend guide',
      price: 1234.5,
      isActive: true
    };
    let response: ProductResponse | undefined;
    service.create(payload).subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(apiUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(payload);
    request.flush(product);

    expect(response).toEqual(product);
  });

  it('updates a product with the request payload', () => {
    const payload: UpdateProductRequest = {
      productCode: 'BK-001',
      categoryId: 7,
      productName: 'Angular Guide',
      sku: 'ANG-001',
      description: 'Updated description',
      price: 1100,
      isActive: false
    };
    let response: ProductResponse | undefined;
    service.update(12, payload).subscribe((value) => (response = value));

    const request = httpTestingController.expectOne(`${apiUrl}/12`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(payload);
    request.flush(product);

    expect(response).toEqual(product);
  });

  it('deletes a product', () => {
    let completed = false;
    service.delete(12).subscribe({ complete: () => (completed = true) });

    const request = httpTestingController.expectOne(`${apiUrl}/12`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null);

    expect(completed).toBe(true);
  });

  it('propagates product API errors', () => {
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
