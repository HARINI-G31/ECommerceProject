import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { App } from './app';
import { routes } from './app.routes';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideRouter(routes)],
    })
      .compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should render the router outlet', () => {
    const fixture = TestBed.createComponent(App);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('router-outlet')).not.toBeNull();
  });

  it('protects customer and admin routes with the required roles', () => {
    const roleRoutes = [
      ['customer/dashboard', 'Customer'],
      ['admin/dashboard', 'Admin'],
      ['admin/customers', 'Admin']
    ];

    for (const [path, role] of roleRoutes) {
      const route = routes.find((candidate) => candidate.path === path);

      expect(route?.canActivate).toEqual([authGuard, roleGuard]);
      expect(route?.data?.['role']).toBe(role);
    }
  });

  it('protects category and product routes with authentication only', () => {
    for (const path of ['categories', 'products']) {
      const route = routes.find((candidate) => candidate.path === path);

      expect(route?.canActivate).toEqual([authGuard]);
    }
  });

  it('keeps login and register routes public', () => {
    for (const path of ['login', 'register']) {
      const route = routes.find((candidate) => candidate.path === path);

      expect(route?.canActivate).toBeUndefined();
    }
  });
});
