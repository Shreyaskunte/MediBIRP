import { Component } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Auth, RegisterDto } from '../auth';

@Component({
  selector: 'app-register',
  standalone: false,
  templateUrl: './register.html',
  styleUrl: './register.css',
})
export class Register {
    registerForm: FormGroup;
    message = '';

    constructor(private fb: FormBuilder, private auth: Auth, private router: Router) {
    this.registerForm = this.fb.group({
      email: ['', [Validators.required, Validators.email]],
      password: ['', Validators.required]
    });
  }

  onSubmit(): void {
    if (this.registerForm.valid) {
      const dto: RegisterDto = this.registerForm.value;

      this.auth.register(dto).subscribe({
        next: () => {
          this.message = 'Registration successful';
          this.router.navigate(['/login']);
        },
        error: () => {
          this.message = 'Registration failed';
        }
      });
    }
  }
}
