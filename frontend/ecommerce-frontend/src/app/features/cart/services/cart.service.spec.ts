import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { firstValueFrom } from 'rxjs';

import { API_BASE_URL } from '../../../core/services/api-url';
import { CartResponse } from '../models/cart.model';
import { CartService } from './cart.service';

describe('CartService', () => {
  let service: CartService;
  let http: HttpTestingController;
  const apiUrl = `${API_BASE_URL}/Cart`;

  const emptyCart: CartResponse = {
    cartId: 1,
    items: [],
    totalItemCount: 0,
    cartSubtotal: 0,
    cartTotal: 0
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()]
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  function createService(): CartService {
    service = TestBed.inject(CartService);
    const request = http.expectOne(apiUrl);
    request.flush(emptyCart);
    return service;
  }

  it('retrieves cart and exposes reactive initial state', async () => {
    const cartService = createService();
    expect(await firstValueFrom(cartService.cartCount$)).toBe(0);
    expect(await firstValueFrom(cartService.cartSubtotal$)).toBe(0);
  });

  it('adds a product with the expected HTTP request', () => {
    const cartService = createService();
    const result = firstValueFrom(cartService.addProduct(12, 2));

    const request = http.expectOne(`${apiUrl}/items`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ productId: 12, quantity: 2 });
    request.flush({
      ...emptyCart,
      totalItemCount: 2,
      cartSubtotal: 20,
      cartTotal: 20,
      items: [{
        cartItemId: 5,
        productId: 12,
        productName: 'Angular Guide',
        productCode: 'BK-001',
        sku: 'ANG-001',
        unitPrice: 10,
        quantity: 2,
        itemSubtotal: 20,
        availableStock: 10
      }]
    });

    return result.then(cart => {
      expect(cart.totalItemCount).toBe(2);
      expect(cartService.snapshot.items).toHaveLength(1);
    });
  });

  it('prevents quantity above stock for existing items', async () => {
    const cartService = createService();
    const initialAdd = firstValueFrom(cartService.addProduct(12, 10));
    const addRequest = http.expectOne(`${apiUrl}/items`);
    addRequest.flush({
      ...emptyCart,
      items: [{
        cartItemId: 5,
        productId: 12,
        productName: 'Angular Guide',
        productCode: 'BK-001',
        sku: 'ANG-001',
        unitPrice: 10,
        quantity: 10,
        itemSubtotal: 100,
        availableStock: 10
      }],
      totalItemCount: 10,
      cartSubtotal: 100,
      cartTotal: 100
    });
    await initialAdd;

    await expect(firstValueFrom(cartService.addProduct(12))).rejects.toBeTruthy();
  });

  it('updates quantity and removes items', () => {
    const cartService = createService();
    const initialAdd = firstValueFrom(cartService.addProduct(12));
    const addRequest = http.expectOne(`${apiUrl}/items`);
    addRequest.flush({
      ...emptyCart,
      items: [{
        cartItemId: 5,
        productId: 12,
        productName: 'Angular Guide',
        productCode: 'BK-001',
        sku: 'ANG-001',
        unitPrice: 10,
        quantity: 1,
        itemSubtotal: 10,
        availableStock: 10
      }],
      totalItemCount: 1,
      cartSubtotal: 10,
      cartTotal: 10
    });
    void initialAdd;

    cartService.updateQuantity(5, 3).subscribe();
    const updateRequest = http.expectOne(`${apiUrl}/items/5`);
    expect(updateRequest.request.method).toBe('PUT');
    expect(updateRequest.request.body).toEqual({ quantity: 3 });
    updateRequest.flush({ ...emptyCart, totalItemCount: 3, cartSubtotal: 30, cartTotal: 30 });

    cartService.removeItem(5).subscribe();
    const removeRequest = http.expectOne(`${apiUrl}/items/5`);
    expect(removeRequest.request.method).toBe('DELETE');
    removeRequest.flush(null);
    const reloadRequest = http.expectOne(apiUrl);
    reloadRequest.flush(emptyCart);
  });
});
