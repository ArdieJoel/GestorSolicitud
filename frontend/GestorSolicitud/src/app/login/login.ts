import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from '../services/auth';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {
  username: string = '';
  password: string = '';

  constructor(private authService: Auth, private router: Router) { }

  onLogin() {
    this.authService.login({
      username: this.username, 
      password:this.password}).subscribe({
      next: (res) => {
        this.authService.saveToken(res.token);
        alert('Login exitoso');
        this.router.navigate(['/home']);
      },
      error: () => alert('Usuario o contraseña incorrectos')
    });
  }
}
