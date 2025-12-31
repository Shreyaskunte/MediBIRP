import { CanActivate, Router } from '@angular/router';
import { Injectable } from '@angular/core';
import { Auth } from './auth';

@Injectable({
  providedIn: 'root'
})

export class AuthGuard implements CanActivate {

  constructor(
    private auth: Auth,
    private router: Router
  ) {}

  canActivate(): boolean {
    const token = this.auth.getToken();

    if (token) {
      return true; // ✅ allow access
    }

    this.router.navigate(['/login']);
    return false;
  }
}
