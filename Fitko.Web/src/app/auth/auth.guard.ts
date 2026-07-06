import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { getUserIdCookie } from '../shared/auth-cookie';

export const requireUser: CanActivateFn = () => {
  if (getUserIdCookie()) {
    return true;
  }

  return inject(Router).createUrlTree(['/']);
};
