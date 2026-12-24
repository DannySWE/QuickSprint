import { inject } from '@angular/core';
import { CanActivateChildFn, Router } from '@angular/router';
import { AuthService } from './auth.service';

export const authGuard: CanActivateChildFn = (route, state) => {

  type ClaimPredicate = (claims: any) => boolean;
  const authService = inject(AuthService);
  const router = inject(Router);

  if(authService.isLoggedIn())
  {
    const claimReq = route.data['claimReq'] as ClaimPredicate | undefined;

    if(claimReq)
    {
      const claims = authService.getClaims();
      if(!claimReq(claims))
      {
        alert('forbidden');
        return false;
      }
    }
    return true;
  }
  else{
    return router.createUrlTree(['/home']);
  }
};
