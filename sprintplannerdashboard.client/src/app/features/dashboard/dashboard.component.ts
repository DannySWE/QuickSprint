import { Component, effect, inject, OnInit } from '@angular/core';
import { AuthService } from '../../core/auth/auth.service';
import { Router, RouterOutlet } from '@angular/router';
import { SideNavComponent } from '../../shared/features/side-nav/side-nav.component';

@Component({
  selector: 'quicksprint-dashboard',
  standalone: true,
  imports: [SideNavComponent, RouterOutlet],
  styleUrl: './dashboard.component.css',
  templateUrl: './dashboard.component.html',
})
export class DashboardComponent implements OnInit{
  
  authService = inject(AuthService);
  router = inject(Router);

  constructor() {
    let loggedInEffect = effect(() => {
    if(!this.authService.loggedInToken())
    {
      this.router.navigateByUrl('/home');
    }
    });
  }

  ngOnInit(): void {
    if(!this.authService.isLoggedIn())
      this.router.navigateByUrl('/home');
  }

  onClickGetTokens(event: Event)
  {
    console.log(this.authService.getTokens());
  }
  onClickGetClaims(event: Event)
  {
    console.log(this.authService.getClaims());
  }
  
}
