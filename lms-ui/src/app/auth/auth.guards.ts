import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth';

export const authGuard: CanActivateFn = (_route, state) =>
  inject(AuthService).currentUser()
    ? true
    : inject(Router).createUrlTree(['/login'], { queryParams: { returnUrl: state.url } });

export const adminGuard: CanActivateFn = () =>
  inject(AuthService).isAdmin() ? true : inject(Router).createUrlTree(['/courses']);

export const guestGuard: CanActivateFn = () =>
  inject(AuthService).currentUser() ? inject(Router).createUrlTree(['/courses']) : true;
