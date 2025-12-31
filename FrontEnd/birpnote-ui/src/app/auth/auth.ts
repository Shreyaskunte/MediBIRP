import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { BehaviorSubject, Observable } from 'rxjs';

export interface RegisterDto {
  email: string;
  password: string;
}

export interface LoginDto {
  email: string;
  password: string;
}

@Injectable({
  providedIn: 'root',
})
export class Auth {
  private apiUrl = 'https://localhost:7285/api/users';

  private loggedInSubject = new BehaviorSubject<boolean>(
    !!localStorage.getItem('jwt') // ✅ sync with localStorage
  );

  isLoggedIn$ = this.loggedInSubject.asObservable();

  constructor(private http: HttpClient) {}

// 🔹 sync-safe method
  isLoggedIn(): boolean {
    return !!localStorage.getItem('jwt');
  }

  register(dto: RegisterDto): Observable<any> {
    return this.http.post(`${this.apiUrl}/register`, dto);
  }

  login(dto: LoginDto): Observable<{ token: string }> {
    return this.http.post<{ token: string }>(`${this.apiUrl}/login`, dto);
  }

  saveToken(token: string) {
    localStorage.setItem('jwt', token);
    this.loggedInSubject.next(true); // ✅ notify navbar
  }

  getToken(): string | null {
    return localStorage.getItem('jwt');
  }

  logout() {
    localStorage.removeItem('jwt');
    localStorage.removeItem('userEmail');
    this.loggedInSubject.next(false); // ✅ notify navbar
  }

  saveUser(email: string): void {
  localStorage.setItem('userEmail', email);
  }

  getUserEmail(): string | null {
    return localStorage.getItem('userEmail');
  }
}
