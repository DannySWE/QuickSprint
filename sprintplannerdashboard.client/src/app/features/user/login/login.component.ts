import { Component, inject, OnInit, signal } from '@angular/core';
import { AuthService } from '../../../core/auth/auth.service';
import { LoginFormModel } from './models/login-form-model';
import { email, form, FormField, required } from '@angular/forms/signals';
import { AppRoutingModule } from '../../../app-routing-module';
import { Router, RouterLink } from '@angular/router';
import { TokenModel } from './models/token-model';

@Component({
  selector: 'quicksprint-login',
  standalone: true,
  imports: [FormField, RouterLink],
  styleUrl: './login.component.css',
  templateUrl: './login.component.html',
})
export class LoginComponent implements OnInit{
  authService = inject(AuthService);
  router = inject(Router);
  loginModel = signal<LoginFormModel>(
    {
      email: '',
      password: ''
    });

  loginForm = form(this.loginModel, (schemaPath) => 
    {
      required(schemaPath.email, {message: 'Email is required.'});
      email(schemaPath.email, {message: 'Please enter a valid email address.'})
      required(schemaPath.password, {message: 'Password is required.'});
  });
  serverLoginError = signal<string>('');

  ngOnInit(): void {
    if(this.authService.isLoggedIn())
      this.router.navigateByUrl('/dashboard');
  }

  loginUser(event: Event)
  {
    event.preventDefault();
    console.log(event);

    if(this.loginForm.email().valid() && this.loginForm.password().valid())
    {
      this.authService.loginUser(this.loginModel()).subscribe(
        {
          next: (res: TokenModel) => {
            this.serverLoginError.set('');
            console.log(res);
            this.router.navigateByUrl('/dashboard');
          },
          error: err => {
            if(err.status == 400)
              {
                console.log(`Server side error message: ${err.error.message}.`);
                this.serverLoginError.set(err.error.message);
              }
          }
        }
      )
      
    }
  }
}
