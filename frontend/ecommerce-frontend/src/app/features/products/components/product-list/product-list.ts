
import { AsyncPipe, CurrencyPipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import {
  BehaviorSubject,
  Observable,
  catchError,
  combineLatest,
  debounceTime,
  distinctUntilChanged,
  filter,
  finalize,
  of,
  shareReplay,
  switchMap,
  tap
} from 'rxjs';

import { ProductService } from '../../services/product.service';
import { ProductSearchResponse } from '../../models/product.model';
import { StatusBadge } from '../../../../shared/components/status-badge/status-badge';
import { StatusHighlightDirective } from '../../../../shared/directives/status-highlight.directive';
import { CategoryService } from '../../../categories/services/category.service';
import { CategoryResponse } from '../../../categories/models/category.model';
import { CartService } from '../../../cart/services/cart.service';

type SortOption = 'name-asc' | 'name-desc' | 'price-asc' | 'price-desc';

@Component({
  selector: 'app-product-list',
  standalone: true,
  imports: [AsyncPipe, CurrencyPipe, StatusBadge, StatusHighlightDirective],
  templateUrl: './product-list.html',
  styleUrl: './product-list.css'
})
export class ProductList {
  private readonly productService = inject(ProductService);
  private readonly categoryService = inject(CategoryService);
  readonly cartService = inject(CartService);

  isLoading = signal(false);
  errorMessage = signal('');
  priceError = signal('');
  cartMessage = signal('');

  readonly searchTerm$ = new BehaviorSubject<string>('');
  readonly categoryId$ = new BehaviorSubject<number | null>(null);
  readonly minPrice$ = new BehaviorSubject<number | null>(null);
  readonly maxPrice$ = new BehaviorSubject<number | null>(null);
  readonly sort$ = new BehaviorSubject<SortOption>('name-asc');
  readonly pageNumber$ = new BehaviorSubject<number>(1);
  readonly pageSize$ = new BehaviorSubject<number>(10);

  readonly categories$: Observable<CategoryResponse[]> =
    this.categoryService.getAll().pipe(
      catchError(() => of([])),
      shareReplay({ bufferSize: 1, refCount: true })
    );

  readonly productResult$: Observable<ProductSearchResponse> = combineLatest([
    this.searchTerm$.pipe(debounceTime(300), distinctUntilChanged()),
    this.categoryId$,
    this.minPrice$,
    this.maxPrice$,
    this.sort$,
    this.pageNumber$,
    this.pageSize$
  ]).pipe(
    filter(([, , minPrice, maxPrice]) =>
      !(minPrice !== null && minPrice < 0) &&
      !(maxPrice !== null && maxPrice < 0) &&
      !(minPrice !== null && maxPrice !== null && minPrice > maxPrice)),
    tap(() => {
      this.errorMessage.set('');
      this.isLoading.set(true);
    }),
    switchMap(([searchTerm, categoryId, minPrice, maxPrice, sort, pageNumber, pageSize]) => {
      const [sortBy, sortOrder] = sort.split('-') as ['name' | 'price', 'asc' | 'desc'];
      return this.productService.search({
        searchTerm: searchTerm || undefined,
        categoryId: categoryId ?? undefined,
        minPrice: minPrice ?? undefined,
        maxPrice: maxPrice ?? undefined,
        sortBy,
        sortOrder,
        pageNumber,
        pageSize
      }).pipe(
        catchError(() => {
          this.errorMessage.set('Unable to load products. Please try again.');
          return of(this.emptyResult(pageNumber, pageSize));
        }),
        finalize(() => this.isLoading.set(false))
      );
    }),
    shareReplay({ bufferSize: 1, refCount: true })
  );

  onSearch(value: string): void {
    this.searchTerm$.next(value);
    this.pageNumber$.next(1);
  }

  onCategoryChange(value: string): void {
    this.categoryId$.next(value ? Number(value) : null);
    this.pageNumber$.next(1);
  }

  onMinPriceChange(value: string): void {
    this.minPrice$.next(value ? Number(value) : null);
    this.updatePriceValidation();
  }

  onMaxPriceChange(value: string): void {
    this.maxPrice$.next(value ? Number(value) : null);
    this.updatePriceValidation();
  }

  clearPriceFilters(): void {
    this.minPrice$.next(null);
    this.maxPrice$.next(null);
    this.priceError.set('');
    this.pageNumber$.next(1);
  }

  onSortChange(value: SortOption): void {
    this.sort$.next(value);
    this.pageNumber$.next(1);
  }

  onPageSizeChange(value: string): void {
    this.pageSize$.next(Number(value));
    this.pageNumber$.next(1);
  }

  previousPage(): void {
    const page = this.pageNumber$.value;
    if (page > 1) {
      this.pageNumber$.next(page - 1);
    }
  }

  nextPage(): void {
    this.pageNumber$.next(this.pageNumber$.value + 1);
  }

  goToPage(page: number): void {
    this.pageNumber$.next(page);
  }

  loadProducts(): void {
    this.pageNumber$.next(this.pageNumber$.value);
  }

  addToCart(productId: number): void {
    this.cartMessage.set('');
    this.cartService.addProduct(productId).subscribe({
      next: () => this.cartMessage.set('Product added to cart.'),
      error: () => undefined
    });
  }

  private updatePriceValidation(): void {
    const min = this.minPrice$.value;
    const max = this.maxPrice$.value;

    if ((min !== null && min < 0) || (max !== null && max < 0)) {
      this.priceError.set('Prices cannot be negative.');
      return;
    }
    if (min !== null && max !== null && min > max) {
      this.priceError.set('Minimum price cannot exceed maximum price.');
      return;
    }

    this.priceError.set('');
    this.pageNumber$.next(1);
  }

  private emptyResult(pageNumber: number, pageSize: number): ProductSearchResponse {
    return {
      products: [],
      pageNumber,
      pageSize,
      totalRecords: 0,
      totalPages: 0,
      hasPreviousPage: false,
      hasNextPage: false
    };
  }
}
