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
import { authGuard } from './auth.guard';

describe('authGuard', () => {
  const authServiceMock = {
    getToken: vi.fn<() => string | null>(),
    getCurrentUser: vi.fn<() => LoginResponse | null>()
  };
  let router: Router;

  beforeEach(() => {
    authServiceMock.getToken.mockReset().mockReturnValue('valid-token');
    authServiceMock.getCurrentUser.mockReset().mockReturnValue({
      token: 'valid-token',
      userId: 'customer-id',
      userCode: 'Customer 01',
      email: 'customer@example.com',
      role: 'Customer',
      expiresAt: ''
    });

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

  function runGuard(): ReturnType<typeof authGuard> {
    return TestBed.runInInjectionContext(() =>
      authGuard(
        { data: {} } as ActivatedRouteSnapshot,
        { url: '/protected' } as RouterStateSnapshot
      )
    );
  }

  it('allows an authenticated user with a token and stored user', () => {
    expect(runGuard()).toBe(true);
  });

  it('redirects an unauthenticated user to login', () => {
    authServiceMock.getToken.mockReturnValue(null);
    authServiceMock.getCurrentUser.mockReturnValue(null);

    const result = runGuard();

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login');
  });

  it('rejects a session with no token', () => {
    authServiceMock.getToken.mockReturnValue(null);

    const result = runGuard();

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login');
  });

  it('rejects a session with no stored user', () => {
    authServiceMock.getCurrentUser.mockReturnValue(null);

    const result = runGuard();

    expect(result).toBeInstanceOf(UrlTree);
    expect(router.serializeUrl(result as UrlTree)).toBe('/login');
  });
});
