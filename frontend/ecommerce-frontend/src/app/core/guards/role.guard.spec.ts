import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  Router,
  RouterStateSnapshot,
  UrlTree,
  provideRouter
} from '@angular/router';

import { LoginResponse } from '../models/login-response.model';
import { AuthService } from '../services/auth';
import { roleGuard } from './role.guard';

describe('roleGuard', () => {
  const authServiceMock = {
    getToken: vi.fn<() => string | null>(),
    getCurrentUser: vi.fn<() => LoginResponse | null>()
  };
  let router: Router;

  beforeEach(() => {
    authServiceMock.getToken.mockReset().mockReturnValue('valid-token');
    authServiceMock.getCurrentUser.mockReset().mockReturnValue(userWithRole('Admin'));

    TestBed.configureTestingModule({
      providers: [
        { provide: AuthService, useValue: authServiceMock },
        provideRouter([])
      ]
    });

    router = TestBed.inject(Router);
    vi.spyOn(router, 'createUrlTree').mockImplementation((commands) =>
      router.parseUrl(
        commands.map(String).join('/').replace(/^\/?/, '/')
      )
    );
  });

  afterEach(() => {
    vi.restoreAllMocks();
  });

  function userWithRole(role: string): LoginResponse {
    return {
      token: 'valid-token',
      userId: 'user-id',
      userCode: 'User 01',
      email: 'user@example.com',
      role,
      expiresAt: ''
    };
  }

  function runGuard(role: unknown, includeRole = true): ReturnType<typeof roleGuard> {
    const data = includeRole ? { role } : {};

    return TestBed.runInInjectionContext(() =>
      roleGuard(
        { data } as ActivatedRouteSnapshot,
        { url: '/protected' } as RouterStateSnapshot
      )
    );
  }

  function expectRedirect(result: ReturnType<typeof roleGuard>, path: string): void {
    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe(path);
  }

  it('allows an admin to access an Admin route', () => {
    expect(runGuard('Admin')).toBe(true);
  });

  it('allows a customer to access a Customer route', () => {
    authServiceMock.getCurrentUser.mockReturnValue(userWithRole('Customer'));

    expect(runGuard('Customer')).toBe(true);
  });

  it('redirects a customer away from an Admin route to their dashboard', () => {
    authServiceMock.getCurrentUser.mockReturnValue(userWithRole('Customer'));

    expectRedirect(runGuard('Admin'), '/customer/dashboard');
  });

  it('redirects an admin away from a Customer route to their dashboard', () => {
    expectRedirect(runGuard('Customer'), '/admin/dashboard');
  });

  it('redirects unauthenticated users to login', () => {
    authServiceMock.getToken.mockReturnValue(null);
    authServiceMock.getCurrentUser.mockReturnValue(null);

    expectRedirect(runGuard('Admin'), '/login');
  });

  it('redirects a session with no token to login', () => {
    authServiceMock.getToken.mockReturnValue(null);

    expectRedirect(runGuard('Admin'), '/login');
  });

  it('redirects a session with no stored user to login', () => {
    authServiceMock.getCurrentUser.mockReturnValue(null);

    expectRedirect(runGuard('Admin'), '/login');
  });

  it('compares roles without case sensitivity', () => {
    authServiceMock.getCurrentUser.mockReturnValue(userWithRole('cUsToMeR'));

    expect(runGuard('CUSTOMER')).toBe(true);
  });

  it('redirects safely when the required role is missing or invalid', () => {
    expectRedirect(runGuard(undefined, false), '/login');
    expectRedirect(runGuard('superuser'), '/login');
  });

  it('redirects users with an unsupported stored role to login', () => {
    authServiceMock.getCurrentUser.mockReturnValue(userWithRole('manager'));

    expectRedirect(runGuard('Admin'), '/login');
  });
});
