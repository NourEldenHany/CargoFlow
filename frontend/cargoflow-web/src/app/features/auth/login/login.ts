import { ChangeDetectorRef, Component, inject } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { AuthService } from '../../../core/auth/auth.service';
import { Router, RouterLink  } from '@angular/router';
import { finalize } from 'rxjs';
import { HttpErrorResponse } from '@angular/common/http';
import { AuthStateService } from '../../../core/auth/auth-state.service';
@Component({
  selector: 'app-login',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './login.html',
  styleUrl: './login.scss',
})
export class Login {
  private readonly fb = inject(FormBuilder);
  private readonly authService = inject(AuthService);
  private readonly router = inject(Router);
  private readonly authState = inject(AuthStateService);
  private readonly cdr = inject(ChangeDetectorRef);
  isLoading = false;
  authError: string | null = null;

  readonly form = this.fb.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]]
  });

  onSubmit(): void {
    if (this.form.invalid || this.isLoading) {
      this.form.markAllAsTouched();
      return;
    }

    this.authError = null;
    this.isLoading = true;

    this.authService.login(this.form.getRawValue())
      .pipe(
        finalize(() => {
  this.isLoading = false;
  this.cdr.markForCheck();
})
      )
      .subscribe({
        next: (response) => {
          this.authState.setSession(response);
          if(this.authState.isPlatformAdmin()){
          this.router.navigate(['platform'])
          }
        },
        error: (error: HttpErrorResponse) => {
          this.authError =
            error.error?.detail ??
            error.error?.title ??
            'Unable to sign in. Please try again.';
        }
      });
  }
}