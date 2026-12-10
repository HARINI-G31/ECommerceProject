import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';

import { AuthService } from '../../../core/services/auth';
import { AdminDashboard } from './admin-dashboard';

describe('AdminDashboard', () => {
  let fixture: ComponentFixture<AdminDashboard>;
  const authServiceMock = {
    getCurrentUser: vi.fn(),
    logout: vi.fn()
  };
  beforeEach(async () => {
    vi.clearAllMocks();
    authServiceMock.getCurrentUser.mockReturnValue({
      token: 'test-token',
      userId: 'admin-id',
      userCode: 'Admin 01',
      email: 'admin@example.com',
      role: 'Admin',
      expiresAt: ''
    });

    await TestBed.configureTestingModule({
      imports: [AdminDashboard],
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        provideRouter([])
      ]
    }).compileComponents();

    fixture = TestBed.createComponent(AdminDashboard);
    fixture.detectChanges();
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  it('creates the dashboard and displays the administrator identity', () => {
    expect(fixture.componentInstance).toBeTruthy();
    expect(fixture.nativeElement.textContent).toContain('Admin 01');
    expect(fixture.nativeElement.textContent).toContain('Admin');
  });

  it('provides customer, category, and product management destinations', () => {
    const element = fixture.nativeElement as HTMLElement;

    expect(element.querySelector('.management-card a[href="/admin/customers"]')?.textContent).toContain('View Customers');
    expect(element.querySelector('.management-card a[href="/categories"]')?.textContent).toContain('View Categories');
    expect(element.querySelector('.management-card a[href="/products"]')?.textContent).toContain('View Products');
    expect(element.textContent).toContain('not available yet');
  });

  it('clears authentication and navigates to login on logout', () => {
    const navigateSpy = vi.spyOn(TestBed.inject(Router), 'navigate');
    fixture.componentInstance.logout();

    expect(authServiceMock.logout).toHaveBeenCalledOnce();
    expect(navigateSpy).toHaveBeenCalledWith(['/login']);
  });
});
