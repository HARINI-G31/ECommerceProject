import { Component, inject } from '@angular/core';
import { Router, RouterLink } from '@angular/router';

import { AuthService } from '../../../core/services/auth';
import { CategoryList } from '../../categories/components/category-list/category-list';
import { ProductList } from '../../products/components/product-list/product-list';

@Component({
  selector: 'app-customer-dashboard',
  standalone: true,
  imports: [RouterLink, CategoryList, ProductList],
  templateUrl: './customer-dashboard.html',
  styleUrl: './customer-dashboard.css'
})
export class CustomerDashboard {
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);

  readonly currentUser = this.authService.getCurrentUser();

  get displayName(): string {
    return this.currentUser?.userCode || this.currentUser?.email || 'Customer';
  }

  logout(): void {
    this.authService.logout();
    void this.router.navigate(['/login']);
  }
}
