import { Component, inject, OnInit, signal } from '@angular/core';
import { AuthService } from '../../../core/auth/auth.service';
import { RegisterFormModel } from './models/register-form-model';
import { email, form, required, validate, FormField } from '@angular/forms/signals';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'quicksprint-register',
  standalone: true,
  imports: [FormField, RouterLink],
  styleUrl: './register.component.css',
  templateUrl: './register.component.html',
})
export class RegisterComponent implements OnInit{

  authService = inject(AuthService);
  router = inject(Router);
  serverSideErrors = signal([{description: ''}]);
  registerModel = signal<RegisterFormModel>(
    {
      email: '',
      password: '',
      verifyPassword: ''
  });
  registerForm = form(this.registerModel, (schemaPath) => {
    required(schemaPath.email, {message: 'Email required'});
    email(schemaPath.email, {message: 'Valid email required'});
    required(schemaPath.password, {message: 'Password required'});
    required(schemaPath.verifyPassword, {message: 'Verify password'});

    validate(schemaPath.verifyPassword, () => {
      if(schemaPath.password != schemaPath.verifyPassword)
      {
        return {
          kind: 'Password mismatch',
          message: 'Verify password does not match.'
        }
      }
      return undefined;
    });

  });

  ngOnInit(): void {
    if(this.authService.isLoggedIn())
      this.router.navigateByUrl('/dashboard');
  }

  registerUser(event: Event)
  {
    event.preventDefault();
    console.log('Register user method reached');
    console.log(this.registerModel());

    this.authService.registerUser(this.registerModel()).subscribe({
      next: (res:any) => {
        console.log(res);
        this.router.navigateByUrl("/home");
      },
      error: err => {
        console.log(err);
        if(err.length > 0)
        {
          for (let e of err.error.errors)
          {
            console.log(e.description);
          }
          this.serverSideErrors.set(err.error.errors);
        }
        
      }
    })
  }
}
