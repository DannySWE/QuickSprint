import { Component, inject } from '@angular/core';
import { AuthService } from '../../../core/auth/auth.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'quicksprint-side-nav',
  standalone: true,
  styleUrl: './side-nav.component.css',
  templateUrl: './side-nav.component.html',
  imports: [RouterLink]
})
export class SideNavComponent {
  authService = inject(AuthService);
  router = inject(Router);

  logOut()
  {
    this.authService.deleteTokens();
    this.router.navigateByUrl('/home');
  }
}
