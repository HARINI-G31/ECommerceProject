import { AsyncPipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../../core/services/auth';
import { CategoryList } from '../../categories/components/category-list/category-list';
import { ProductList } from '../../products/components/product-list/product-list';
import { CartService } from '../../cart/services/cart.service';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  imports: [AsyncPipe, RouterLink, CategoryList, ProductList],
  templateUrl: './customer-dashboard.html',
  styleUrl: './customer-dashboard.css'
})
export class CustomerDashboard {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly cartService = inject(CartService);

  readonly currentUser = this.authService.getCurrentUser();
  readonly cartCount$ = this.cartService.cartCount$;

  get displayName(): string {
    return this.currentUser?.userCode || this.currentUser?.email || 'Customer';
  }

  logout(): void {
    this.authService.logout();
    void this.router.navigate(['/login']);
  }
}
