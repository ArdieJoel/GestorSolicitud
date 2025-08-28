import { Component } from '@angular/core';
import { Router } from '@angular/router';
import { Auth } from '../services/auth';
import { FormsModule } from '@angular/forms';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './register.html',
  styleUrl: './register.css'
})
export class Register {
  username: string = '';
  password: string = '';
  confirmPassword: string = '';

  constructor(private authService: Auth, private router: Router) { }

  onRegister() {
    if (this.password !== this.confirmPassword) {
      alert('Las contraseñas no coinciden');
      return;
    }
    this.authService.register({
      username: this.username,
      password: this.password,      
    }).subscribe({
      next: (res) => {
        alert('Registro exitoso');
        this.router.navigate(['/login']);
      },
      error: () => alert('Error al registrarse')
    });
  }
}
