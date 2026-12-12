import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Observable, Subject, of, throwError } from 'rxjs';
import { ProductResponse, ProductSearchResponse } from '../../models/product.model';
import { ProductService } from '../../services/product.service';
import { CategoryService } from '../../../categories/services/category.service';
import { CartService } from '../../../cart/services/cart.service';
import { ProductList } from './product-list';

describe('ProductList', () => {
  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;

  const productServiceMock = {
    search: vi.fn<(request: unknown) => Observable<ProductSearchResponse>>()
  };
  const categoryServiceMock = {
    getAll: vi.fn<() => Observable<unknown[]>>()
  };
  const cartServiceMock = {
    error$: of(''),
    addProduct: vi.fn(() => of({
      cartId: 1,
      items: [],
      totalItemCount: 0,
      cartSubtotal: 0,
      cartTotal: 0
    }))
  };

  beforeEach(async () => {
    vi.useFakeTimers();
    productServiceMock.search.mockReset().mockReturnValue(of(emptyResult()));
    categoryServiceMock.getAll.mockReset().mockReturnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [
        { provide: ProductService, useValue: productServiceMock },
        { provide: CategoryService, useValue: categoryServiceMock },
        { provide: CartService, useValue: cartServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductList);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    vi.useRealTimers();
    vi.restoreAllMocks();
  });

  it('creates the component', () => {
    fixture.detectChanges();

    expect(component).toBeTruthy();
  });

  it('shows a loading state until the products arrive', () => {
    const response = new Subject<ProductSearchResponse>();
    productServiceMock.search.mockReturnValue(response.asObservable());

    fixture.detectChanges();
    vi.advanceTimersByTime(300);
    fixture.detectChanges();

    expect(component.isLoading()).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Loading products...');
    response.next(emptyResult());
    response.complete();
    fixture.detectChanges();

    expect(component.isLoading()).toBe(false);
  });

  it('renders product information and active/inactive badges', () => {
    const products: ProductResponse[] = [
      {
        productId: 1,
        productCode: 'BK-001',
        categoryId: 5,
        categoryName: 'Books',
        productName: 'Angular Guide',
        sku: 'ANG-001',
        description: 'A frontend guide',
        price: 1234.5,
        isActive: true,
        createdAt: '2026-01-01T00:00:00Z',
        updatedAt: null
      },
      {
        productId: 2,
        productCode: 'GM-001',
        categoryId: 6,
        categoryName: 'Games',
        productName: 'Chess',
        sku: 'CHS-001',
        description: 'A strategy game',
        price: 250,
        isActive: false,
        createdAt: '2026-01-02T00:00:00Z',
        updatedAt: null
      }
    ];
    productServiceMock.search.mockReturnValue(of({
      ...emptyResult(),
      products,
      totalRecords: products.length,
      totalPages: 1,
      hasPreviousPage: false,
      hasNextPage: false
    }));

    fixture.detectChanges();
    vi.advanceTimersByTime(300);
    fixture.detectChanges();

    const element = fixture.nativeElement as HTMLElement;
    const rows = element.querySelectorAll('tbody tr');
    expect(rows).toHaveLength(2);
    expect(rows[0].textContent).toContain('BK-001');
    expect(rows[0].textContent).toContain('Angular Guide');
    expect(rows[0].textContent).toContain('Books');
    expect(rows[0].textContent).toContain('ANG-001');
    expect(rows[0].textContent).toContain('1,234.50');
    expect(rows[0].querySelector('.status-badge')?.textContent?.trim()).toBe('Active');
    expect(rows[1].textContent).toContain('Chess');
    expect(rows[1].querySelector('.status-badge')?.textContent?.trim()).toBe('Inactive');
  });

  it('shows an error message when loading products fails', () => {
    vi.spyOn(console, 'error').mockImplementation(() => {});
    productServiceMock.search.mockReturnValue(
      throwError(() => new Error('Request failed'))
    );

    fixture.detectChanges();
    vi.advanceTimersByTime(300);
    fixture.detectChanges();

    expect(component.errorMessage()).toContain('Unable to load products');
    expect(fixture.nativeElement.textContent).toContain(
      'Unable to load products. Please try again.'
    );
    const buttons = Array.from(
      fixture.nativeElement.querySelectorAll('button') as NodeListOf<HTMLButtonElement>
    );
    expect(buttons.some((button) => button.textContent?.includes('Retry'))).toBe(true);
  });

  it('shows an empty state when no products are returned', () => {
    fixture.detectChanges();
    vi.advanceTimersByTime(300);
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('No products found.');
    expect(fixture.nativeElement.querySelector('table')).toBeNull();
  });

  it('resets to page one and sends search, filter and sort parameters', () => {
    fixture.detectChanges();
    vi.advanceTimersByTime(300);

    component.onCategoryChange('7');
    component.onMinPriceChange('100');
    component.onMaxPriceChange('500');
    component.onSortChange('price-desc');
    component.onSearch('angular');
    vi.advanceTimersByTime(300);

    expect(component.pageNumber$.value).toBe(1);
    expect(productServiceMock.search).toHaveBeenCalled();
    const request = productServiceMock.search.mock.calls.at(-1)?.[0] as Record<string, unknown>;
    expect(request).toMatchObject({
      searchTerm: 'angular',
      categoryId: 7,
      minPrice: 100,
      maxPrice: 500,
      sortBy: 'price',
      sortOrder: 'desc',
      pageNumber: 1
    });
  });

  it('shows price range validation and clears price filters', () => {
    fixture.detectChanges();

    component.onMinPriceChange('500');
    component.onMaxPriceChange('100');
    expect(component.priceError()).toBe('Minimum price cannot exceed maximum price.');

    component.clearPriceFilters();
    expect(component.minPrice$.value).toBeNull();
    expect(component.maxPrice$.value).toBeNull();
    expect(component.priceError()).toBe('');
  });

  it('supports next and previous pagination boundaries', () => {
    fixture.detectChanges();
    vi.advanceTimersByTime(300);

    component.goToPage(2);
    expect(component.pageNumber$.value).toBe(2);
    component.previousPage();
    expect(component.pageNumber$.value).toBe(1);
    component.previousPage();
    expect(component.pageNumber$.value).toBe(1);

    component.nextPage();
    expect(component.pageNumber$.value).toBe(2);
  });
});

function emptyResult(): ProductSearchResponse {
  return {
    products: [],
    pageNumber: 1,
    pageSize: 10,
    totalRecords: 0,
    totalPages: 0,
    hasPreviousPage: false,
    hasNextPage: false
  };
}
