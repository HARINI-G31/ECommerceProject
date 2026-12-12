import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { BehaviorSubject, of } from 'rxjs';

import { CartResponse } from '../../models/cart.model';
import { CartService } from '../../services/cart.service';
import { Cart } from './cart';

describe('Cart', () => {
  let fixture: ComponentFixture<Cart>;
  const cartSubject = new BehaviorSubject<CartResponse>({
    cartId: 1,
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
    }],
    totalItemCount: 2,
    cartSubtotal: 20,
    cartTotal: 20
  });
  const cartServiceMock = {
    cart$: cartSubject.asObservable(),
    isLoading$: of(false),
    error$: of(''),
    updateQuantity: vi.fn(() => of(cartSubject.value)),
    removeItem: vi.fn(() => of(undefined)),
    load: vi.fn()
  };

  beforeEach(async () => {
    vi.clearAllMocks();
    await TestBed.configureTestingModule({
      imports: [Cart],
      providers: [
        provideRouter([]),
        { provide: CartService, useValue: cartServiceMock }
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(Cart);
    fixture.detectChanges();
  });

  it('renders cart items and totals', () => {
    expect(fixture.nativeElement.textContent).toContain('Angular Guide');
    expect(fixture.nativeElement.textContent).toContain('20');
  });

  it('increases and decreases item quantities', () => {
    fixture.componentInstance.increase(5, 2);
    expect(cartServiceMock.updateQuantity).toHaveBeenCalledWith(5, 3);

    fixture.componentInstance.decrease(5, 2);
    expect(cartServiceMock.updateQuantity).toHaveBeenCalledWith(5, 1);
  });

  it('prevents decreasing below one', () => {
    fixture.componentInstance.decrease(5, 1);
    expect(cartServiceMock.updateQuantity).not.toHaveBeenCalled();
  });

  it('removes an item', () => {
    fixture.componentInstance.remove(5);
    expect(cartServiceMock.removeItem).toHaveBeenCalledWith(5);
  });

  it('shows an empty cart state', () => {
    cartSubject.next({
      cartId: 0,
      items: [],
      totalItemCount: 0,
      cartSubtotal: 0,
      cartTotal: 0
    });
    fixture.detectChanges();

    expect(fixture.nativeElement.textContent).toContain('Your cart is empty.');
  });
});
