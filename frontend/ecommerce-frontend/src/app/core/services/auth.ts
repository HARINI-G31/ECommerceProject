
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap } from 'rxjs';

import { API_BASE_URL } from './api-url';

import { LoginRequest } from '../models/login-request.model';
import { LoginResponse } from '../models/login-response.model';
import { RegisterRequest } from '../models/register-request.model';
import { RegisterResponse } from '../models/register-response.model';

@Injectable({
  providedIn: 'root'
})
export class AuthService {

  private http = inject(HttpClient);

  private readonly loginUrl = `${API_BASE_URL}/Auth/login`;
  private readonly registerUrl = `${API_BASE_URL}/Auth/register`;

  // Customer registration
  register(request: RegisterRequest): Observable<RegisterResponse> {
    return this.http.post<RegisterResponse>(
      this.registerUrl,
      request
    );
  }

  // Customer and Admin login
  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(
      this.loginUrl,
      request
    ).pipe(
      tap(response => {
        sessionStorage.setItem('authToken', response.token);
        sessionStorage.setItem('authUser', JSON.stringify(response));
      })
    );
  }

  // Retrieve JWT token
  getToken(): string | null {
    return sessionStorage.getItem('authToken');
  }

  // Retrieve logged-in user details
  getCurrentUser(): LoginResponse | null {
    const user = sessionStorage.getItem('authUser');

    return user ? JSON.parse(user) as LoginResponse : null;
  }

  // Check whether a user is logged in
  isLoggedIn(): boolean {
    return this.getToken() !== null;
  }

  // Logout
  logout(): void {
    sessionStorage.removeItem('authToken');
    sessionStorage.removeItem('authUser');
  }
}
