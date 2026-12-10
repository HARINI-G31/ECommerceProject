import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';

import { AuthService } from '../services/auth';

type UserRole = 'admin' | 'customer';

const dashboardForRole: Record<UserRole, string> = {
  admin: '/admin/dashboard',
  customer: '/customer/dashboard'
};

function normalizeRole(role: unknown): UserRole | null {
  if (typeof role !== 'string') {
    return null;
  }

  const normalizedRole = role.trim().toLowerCase();
  return normalizedRole === 'admin' || normalizedRole === 'customer'
    ? normalizedRole
    : null;
}

export const roleGuard: CanActivateFn = (route, _state) => {
  const authService = inject(AuthService);
  const router = inject(Router);
  const currentUser = authService.getCurrentUser();

  if (!authService.getToken() || !currentUser) {
    return router.createUrlTree(['/login']);
  }

  const userRole = normalizeRole(currentUser.role);
  if (!userRole) {
    return router.createUrlTree(['/login']);
  }

  const requiredRole = normalizeRole(route.data['role']);
  if (!requiredRole) {
    return router.createUrlTree(['/login']);
  }

  if (userRole === requiredRole) {
    return true;
  }

  return router.createUrlTree([dashboardForRole[userRole]]);
};
