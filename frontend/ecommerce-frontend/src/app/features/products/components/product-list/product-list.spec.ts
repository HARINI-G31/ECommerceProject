import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Observable, Subject, of, throwError } from 'rxjs';
import { ProductResponse } from '../../models/product.model';
import { ProductService } from '../../services/product.service';
import { ProductList } from './product-list';

describe('ProductList', () => {
  let component: ProductList;
  let fixture: ComponentFixture<ProductList>;

  const productServiceMock = {
    getAll: vi.fn<() => Observable<ProductResponse[]>>()
  };

  beforeEach(async () => {
    productServiceMock.getAll.mockReset().mockReturnValue(of([]));

    await TestBed.configureTestingModule({
      imports: [ProductList],
      providers: [{ provide: ProductService, useValue: productServiceMock }]
    }).compileComponents();

    fixture = TestBed.createComponent(ProductList);
    component = fixture.componentInstance;
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('creates the component', () => {
    fixture.detectChanges();

    expect(component).toBeTruthy();
  });

  it('shows a loading state until the products arrive', () => {
    const response = new Subject<ProductResponse[]>();
    productServiceMock.getAll.mockReturnValue(response.asObservable());

    fixture.detectChanges();
    expect(component.isLoading()).toBe(true);
    expect(fixture.nativeElement.textContent).toContain('Loading products...');

    response.next([]);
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
    productServiceMock.getAll.mockReturnValue(of(products));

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
    productServiceMock.getAll.mockReturnValue(
      throwError(() => new Error('Request failed'))
    );

    fixture.detectChanges();

    expect(component.errorMessage()).toContain('Unable to load products');
    expect(fixture.nativeElement.textContent).toContain(
      'Unable to load products. Please try again.'
    );
    expect(fixture.nativeElement.querySelector('button')?.textContent).toContain('Retry');
  });

  it('shows an empty state when no products are returned', () => {
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('No products found.');
    expect(fixture.nativeElement.querySelector('table')).toBeNull();
  });
});
