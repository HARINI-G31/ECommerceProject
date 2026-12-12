import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import {
  BehaviorSubject,
  Observable,
  Subject,
  catchError,
  distinctUntilChanged,
  finalize,
  map,
  of,
  tap,
  throwError
} from 'rxjs';

import { API_BASE_URL } from '../../../core/services/api-url';
import {
  AddCartItemRequest,
  CartResponse,
  UpdateCartItemRequest
} from '../models/cart.model';

@Injectable({ providedIn: 'root' })
export class CartService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${API_BASE_URL}/Cart`;

  private readonly cartSubject = new BehaviorSubject<CartResponse>(this.emptyCart());
  private readonly loadingSubject = new BehaviorSubject<boolean>(false);
  private readonly errorSubject = new BehaviorSubject<string>('');

  // Subject emits explicit refresh requests; it is not used as persistent cart state.
  readonly refreshSubject = new Subject<void>();

  readonly cart$: Observable<CartResponse> = this.cartSubject.asObservable();
  readonly cartCount$: Observable<number> = this.cart$.pipe(
    map(cart => cart.totalItemCount),
    distinctUntilChanged()
  );
  readonly cartSubtotal$: Observable<number> = this.cart$.pipe(
    map(cart => cart.cartSubtotal),
    distinctUntilChanged()
  );
  readonly cartTotal$: Observable<number> = this.cart$.pipe(
    map(cart => cart.cartTotal),
    distinctUntilChanged()
  );
  readonly isLoading$: Observable<boolean> = this.loadingSubject.asObservable();
  readonly error$ = this.errorSubject.asObservable();

  constructor() {
    this.refreshSubject.pipe(
      tap(() => this.load())
    ).subscribe();
    this.load();
  }

  get snapshot(): CartResponse {
    return this.cartSubject.value;
  }

  load(): void {
    this.loadingSubject.next(true);
    this.errorSubject.next('');

    this.http.get<CartResponse>(this.apiUrl).pipe(
      tap(cart => this.cartSubject.next(cart)),
      catchError(error => {
        this.errorSubject.next(this.getErrorMessage(error));
        return of(this.cartSubject.value);
      }),
      finalize(() => this.loadingSubject.next(false))
    ).subscribe();
  }

  addProduct(productId: number, quantity = 1): Observable<CartResponse> {
    const existing = this.snapshot.items.find(item => item.productId === productId);
    if (existing) {
      const combinedQuantity = existing.quantity + quantity;
      if (combinedQuantity > existing.availableStock) {
        this.errorSubject.next('Insufficient stock available.');
        return throwError(() => new Error('Insufficient stock available.'));
      }
    }

    const request: AddCartItemRequest = { productId, quantity };
    this.loadingSubject.next(true);
    this.errorSubject.next('');

    return this.http.post<CartResponse>(`${this.apiUrl}/items`, request).pipe(
      tap(cart => this.cartSubject.next(cart)),
      catchError(error => {
        this.errorSubject.next(this.getErrorMessage(error));
        return throwError(() => error);
      }),
      finalize(() => this.loadingSubject.next(false))
    );
  }

  updateQuantity(cartItemId: number, quantity: number): Observable<CartResponse> {
    if (quantity < 1) {
      this.errorSubject.next('Quantity must be greater than zero.');
      return throwError(() => new Error('Quantity must be greater than zero.'));
    }

    const existing = this.snapshot.items.find(item => item.cartItemId === cartItemId);
    if (existing && quantity > existing.availableStock) {
      this.errorSubject.next('Insufficient stock available.');
      return throwError(() => new Error('Insufficient stock available.'));
    }

    const request: UpdateCartItemRequest = { quantity };
    this.loadingSubject.next(true);
    this.errorSubject.next('');

    return this.http.put<CartResponse>(`${this.apiUrl}/items/${cartItemId}`, request).pipe(
      tap(cart => this.cartSubject.next(cart)),
      catchError(error => {
        this.errorSubject.next(this.getErrorMessage(error));
        return throwError(() => error);
      }),
      finalize(() => this.loadingSubject.next(false))
    );
  }

  removeItem(cartItemId: number): Observable<void> {
    this.loadingSubject.next(true);
    this.errorSubject.next('');

    return this.http.delete<void>(`${this.apiUrl}/items/${cartItemId}`).pipe(
      tap(() => this.load()),
      catchError(error => {
        this.errorSubject.next(this.getErrorMessage(error));
        return throwError(() => error);
      }),
      finalize(() => this.loadingSubject.next(false))
    );
  }

  clearError(): void {
    this.errorSubject.next('');
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 409) {
        return 'Insufficient stock available.';
      }
      if (error.status === 401) {
        return 'Please sign in again.';
      }
      if (error.status === 403) {
        return 'You are not authorized to access the cart.';
      }
      if (typeof error.error?.message === 'string') {
        return error.error.message;
      }
    }
    return 'Unable to update the cart. Please try again.';
  }

  private emptyCart(): CartResponse {
    return {
      cartId: 0,
      items: [],
      totalItemCount: 0,
      cartSubtotal: 0,
      cartTotal: 0
    };
  }
}
