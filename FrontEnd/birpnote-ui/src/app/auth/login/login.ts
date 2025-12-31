import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth, LoginDto } from '../auth';

@Component({
  selector: 'app-login',
  standalone: false,
  templateUrl: './login.html',
  styleUrl: './login.css',
})
export class Login {

    loginForm: FormGroup;
    message = '';

    constructor(
    private fb: FormBuilder,
    private auth: Auth,
    private router: Router
  ) {
    this.loginForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {
    if (this.loginForm.valid) {
      const dto: LoginDto = this.loginForm.value;

      this.auth.login(dto).subscribe({
        next: (res) => {
          this.auth.saveToken(res.token);
          this.auth.saveUser(dto.email);
          this.message = 'Login successful';
          this.router.navigate(['/dashboard']);
        },
        error: () => {
          this.message = 'Invalid credentials';
        }
      });
    }
  }
}
