import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { catchError, tap, throwError } from 'rxjs';
import { Observable } from 'rxjs';
@Injectable({
  providedIn: 'root'
})
export class Auth {
  private apiUrl = 'http://localhost:5130/api/Auth';
  constructor(private http: HttpClient) { }

  login(credentials: { username: string; password: string }): Observable<{ token: string }> {
    const payload = {
      descNombreUsuario: credentials.username,
      descContrasenia: credentials.password
    };

    return this.http.post<{ token: string, username: string}>(`${this.apiUrl}/login`, payload).pipe(
      tap(response => {
        localStorage.setItem('token', response.token);
        localStorage.setItem('usuario', response.username);
      }),
      catchError(err => {
        console.error('Error en login', err);
        return throwError(() => err);
      })
    );
  }


  register(data: { username: string; password: string }) {
    const payload = {
      descNombreUsuario: data.username,
      descContrasenia: data.password
    };

    return this.http.post<{ token: string }>(`${this.apiUrl}/register`, payload)
      .pipe(
        tap(response => {
          localStorage.setItem('token', response.token);
        })
      );
  }

  logout() {
    localStorage.removeItem('token');
  }

  saveToken(token: string) {
    localStorage.setItem('jwt', token);
  }

  isLoggedIn(): boolean {
    return !!localStorage.getItem('token');
  }

  getToken(): string | null {
    return localStorage.getItem('token');
  }
}
