import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { of } from 'rxjs';

import { AuthService } from '../../../core/services/auth';
import { CategoryService } from '../../categories/services/category.service';
import { ProductService } from '../../products/services/product.service';
import { CartService } from '../../cart/services/cart.service';
import { CustomerDashboard } from './customer-dashboard';

describe('CustomerDashboard', () => {
  let fixture: ComponentFixture<CustomerDashboard>;
  const authServiceMock = {
    getCurrentUser: vi.fn(),
    logout: vi.fn()
  };
  beforeEach(async () => {
    vi.clearAllMocks();
    authServiceMock.getCurrentUser.mockReturnValue({
      token: 'test-token',
      userId: 'customer-id',
      userCode: 'Customer 12',
      email: 'customer@example.com',
      role: 'Customer',
      expiresAt: ''
    });

    await TestBed.configureTestingModule({
      imports: [CustomerDashboard],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        provideRouter([]),
        { provide: CategoryService, useValue: { getAll: vi.fn(() => of([])) } },
        { provide: ProductService, useValue: { getAll: vi.fn(() => of([])) } },
        { provide: CartService, useValue: { cartCount$: of(0) } }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(CustomerDashboard);
    fixture.detectChanges();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('creates the dashboard and displays the logged-in customer', () => {
    expect(fixture.componentInstance).toBeTruthy();
    expect(fixture.nativeElement.textContent).toContain('Customer 12');
    expect(fixture.nativeElement.textContent).toContain('customer@example.com');
  });

  it('includes the existing category and product list components', () => {
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('app-category-list')).not.toBeNull();
    expect(element.querySelector('app-product-list')).not.toBeNull();
  });

  it('offers customer navigation without administrative actions', () => {
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('a[href="#categories"]')?.textContent).toContain('Categories');
    expect(element.querySelector('a[href="#products"]')?.textContent).toContain('Products');
    expect(element.textContent).not.toContain('Customer Management');
  });

  it('clears authentication and navigates to login on logout', () => {
    const navigateSpy = vi.spyOn(TestBed.inject(Router), 'navigate');
    fixture.componentInstance.logout();

    expect(authServiceMock.logout).toHaveBeenCalledOnce();
    expect(navigateSpy).toHaveBeenCalledWith(['/login']);
  });
});
