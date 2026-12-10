import { TestBed } from '@angular/core/testing';
import {
  HttpClient,
  HttpErrorResponse,
  HttpHandlerFn,
  HttpRequest,
  HttpResponse,
  provideHttpClient,
  withInterceptors
} from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting
} from '@angular/common/http/testing';
import { Router, provideRouter } from '@angular/router';
import { of, throwError } from 'rxjs';

import { API_BASE_URL } from '../services/api-url';
import { authInterceptor } from './auth-interceptor';

describe('authInterceptor', () => {
  let httpClient: HttpClient;
  let httpTestingController: HttpTestingController;
  let router: Router;

  beforeEach(() => {
    sessionStorage.clear();

    TestBed.configureTestingModule({
      providers: [
        provideRouter([]),
        provideHttpClient(withInterceptors([authInterceptor])),
        provideHttpClientTesting()
      ]
    });

    httpClient = TestBed.inject(HttpClient);
    httpTestingController = TestBed.inject(HttpTestingController);
    router = TestBed.inject(Router);
    vi.spyOn(router, 'navigate').mockResolvedValue(true);
  });

  afterEach(() => {
    httpTestingController.verify();
    sessionStorage.clear();
    vi.restoreAllMocks();
  });

  function runWithError(url: string, error: HttpErrorResponse): unknown {
    const request = new HttpRequest('GET', url);
    const next: HttpHandlerFn = () => throwError(() => error);
    let receivedError: unknown;

    TestBed.runInInjectionContext(() =>
      authInterceptor(request, next).subscribe({
        error: (caughtError: unknown) => {
          receivedError = caughtError;
        }
      })
    );

    return receivedError;
  }

  it('adds a Bearer authorization header when a token exists', () => {
    sessionStorage.setItem('authToken', 'test-token');

    httpClient.get('/api/products').subscribe();
    const request = httpTestingController.expectOne('/api/products');

    expect(request.request.headers.get('Authorization')).toBe('Bearer test-token');
    request.flush([]);
  });

  it('does not add an authorization header when no token exists', () => {
    httpClient.get('/api/products').subscribe();
    const request = httpTestingController.expectOne('/api/products');

    expect(request.request.headers.has('Authorization')).toBe(false);
    request.flush([]);
  });

  it('does not mutate the original request when attaching a token', () => {
    sessionStorage.setItem('authToken', 'test-token');
    const originalRequest = new HttpRequest('GET', '/api/products');
    let forwardedRequest: HttpRequest<unknown> | undefined;
    const next: HttpHandlerFn = (request) => {
      forwardedRequest = request;
      return of(new HttpResponse({ status: 200 }));
    };

    TestBed.runInInjectionContext(() =>
      authInterceptor(originalRequest, next).subscribe()
    );

    expect(forwardedRequest).not.toBe(originalRequest);
    expect(originalRequest.headers.has('Authorization')).toBe(false);
    expect(forwardedRequest?.headers.get('Authorization')).toBe('Bearer test-token');
  });

  it('clears the session and redirects to login on a non-authentication 401', () => {
    sessionStorage.setItem('authToken', 'expired-token');
    sessionStorage.setItem('authUser', '{"role":"Customer"}');
    const error = new HttpErrorResponse({
      error: { message: 'Unauthorized' },
      status: 401,
      statusText: 'Unauthorized'
    });

    const receivedError = runWithError('/api/products', error);

    expect(sessionStorage.getItem('authToken')).toBeNull();
    expect(sessionStorage.getItem('authUser')).toBeNull();
    expect(router.navigate).toHaveBeenCalledWith(['/login']);
    expect(receivedError).toBe(error);
  });

  it.each([
    `${API_BASE_URL}/Auth/login`,
    `${API_BASE_URL}/Auth/register`
  ])('does not redirect or clear the session for a 401 from %s', (url) => {
    sessionStorage.setItem('authToken', 'existing-token');
    sessionStorage.setItem('authUser', '{"role":"Customer"}');
    const error = new HttpErrorResponse({
      status: 401,
      statusText: 'Unauthorized'
    });

    expect(runWithError(url, error)).toBe(error);

    expect(sessionStorage.getItem('authToken')).toBe('existing-token');
    expect(sessionStorage.getItem('authUser')).toBe('{"role":"Customer"}');
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('propagates the original 401 HTTP error', () => {
    const error = new HttpErrorResponse({
      error: { message: 'Unauthorized' },
      status: 401,
      statusText: 'Unauthorized'
    });

    expect(runWithError('/api/products', error)).toBe(error);
  });

  it('keeps the session active and propagates 403 errors without redirecting', () => {
    sessionStorage.setItem('authToken', 'valid-token');
    sessionStorage.setItem('authUser', '{"role":"Customer"}');
    const error = new HttpErrorResponse({
      error: { message: 'Forbidden' },
      status: 403,
      statusText: 'Forbidden'
    });

    expect(runWithError('/api/admin', error)).toBe(error);

    expect(sessionStorage.getItem('authToken')).toBe('valid-token');
    expect(sessionStorage.getItem('authUser')).toBe('{"role":"Customer"}');
    expect(router.navigate).not.toHaveBeenCalled();
  });

  it('preserves the session and propagates non-401/403 HTTP errors', () => {
    sessionStorage.setItem('authToken', 'valid-token');
    sessionStorage.setItem('authUser', '{"role":"Customer"}');
    const error = new HttpErrorResponse({
      error: { message: 'Server error' },
      status: 500,
      statusText: 'Internal Server Error'
    });

    expect(runWithError('/api/products', error)).toBe(error);

    expect(sessionStorage.getItem('authToken')).toBe('valid-token');
    expect(sessionStorage.getItem('authUser')).toBe('{"role":"Customer"}');
    expect(router.navigate).not.toHaveBeenCalled();
  });
});
