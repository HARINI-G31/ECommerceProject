import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { LoginResponse } from '../models/login-response.model';
import { AuthService } from './auth';

describe('AuthService', () => {
  let service: AuthService;

  beforeEach(() => {
    sessionStorage.clear();
    TestBed.configureTestingModule({
      providers: [provideHttpClient()]
    });
    service = TestBed.inject(AuthService);
  });

  afterEach(() => {
    sessionStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('reads the token and current user from session storage', () => {
    const user: LoginResponse = {
      token: 'test-token',
      userId: 'customer-id',
      userCode: 'Customer 01',
      email: 'customer@example.com',
      role: 'Customer',
      expiresAt: ''
    };
    sessionStorage.setItem('authToken', user.token);
    sessionStorage.setItem('authUser', JSON.stringify(user));

    expect(service.getToken()).toBe(user.token);
    expect(service.getCurrentUser()).toEqual(user);
    expect(service.isLoggedIn()).toBe(true);
  });

  it('removes the token and user information on logout', () => {
    sessionStorage.setItem('authToken', 'test-token');
    sessionStorage.setItem('authUser', '{"role":"Customer"}');

    service.logout();

    expect(sessionStorage.getItem('authToken')).toBeNull();
    expect(sessionStorage.getItem('authUser')).toBeNull();
    expect(service.isLoggedIn()).toBe(false);
  });
});
