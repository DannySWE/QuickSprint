import { Component } from '@angular/core';
import { LoginComponent } from '../user/login/login.component';

@Component({
  selector: 'quicksprint-home',
  standalone: true,
  imports: [LoginComponent],
  styleUrl: './home.component.css',
  templateUrl: './home.component.html',
})
export class HomeComponent {}
