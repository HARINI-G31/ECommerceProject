
import { Routes } from '@angular/router';

import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';

export const routes: Routes = [

  // Customer Dashboard
  {
    path: 'customer/dashboard',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' },
    loadComponent: () =>
      import('./features/customer/dashboard/customer-dashboard')
        .then(m => m.CustomerDashboard)
  },

  // Admin Dashboard
  {
    path: 'admin/dashboard',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' },
    loadComponent: () =>
      import('./features/admin/dashboard/admin-dashboard')
        .then(m => m.AdminDashboard)
  },

  // Admin Customer Management
  {
    path: 'admin/customers',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Admin' },
    loadComponent: () =>
      import('./features/admin/customer-management/admin-customer-management')
        .then(m => m.AdminCustomerManagement)
  },

  // Categories
  {
    path: 'categories',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/categories/components/category-list/category-list')
        .then(m => m.CategoryList)
  },

  // Products
  {
    path: 'products',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/products/components/product-list/product-list')
        .then(m => m.ProductList)
  },

  // Shopping Cart
  {
    path: 'cart',
    canActivate: [authGuard, roleGuard],
    data: { role: 'Customer' },
    loadComponent: () =>
      import('./features/cart/components/cart/cart')
        .then(m => m.Cart)
  },

  // Login
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login')
        .then(m => m.Login)
  },

  // Register
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register')
        .then(m => m.Register)
  },

  // Default Route
  {
    path: '',
    redirectTo: 'login',
    pathMatch: 'full'
  },

  // Wildcard Route
  {
    path: '**',
    redirectTo: 'login'
  }
];
