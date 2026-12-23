import { DecimalPipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { Tenant, TenantsService } from './tenants.service';

@Component({
  selector: 'app-tenants',
  imports: [DecimalPipe, ReactiveFormsModule],
  templateUrl: './tenants.html',
  styleUrl: './tenants.scss',
})
export class Tenants {
  private readonly tenantsService = inject(TenantsService);
  private readonly fb = inject(FormBuilder);

  readonly tenants = signal<Tenant[]>([]);
  readonly isLoading = signal(true);
  readonly isSaving = signal(false);
  readonly showForm = signal(false);
  readonly error = signal<string | null>(null);

  readonly kpis = computed(() => {
    const list = this.tenants();
    const count = (status: Tenant['status']) => list.filter(t => t.status === status).length;

    return [
      { label: 'Total Tenants', value: list.length, tone: '' },
      { label: 'Active Tenants', value: count('Active'), tone: 'success' },
      { label: 'Suspended Tenants', value: count('Suspended'), tone: 'danger' },
      { label: 'Tenant Users', value: list.reduce((sum, t) => sum + t.usersCount, 0), tone: '' },
    ];
  });

  readonly form = this.fb.nonNullable.group({
    companyName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
    slug: ['', [Validators.required, Validators.minLength(3), Validators.maxLength(80), Validators.pattern('[a-z0-9]+(-[a-z0-9]+)*')]],
    ownerDisplayName: ['', [Validators.required, Validators.minLength(2), Validators.maxLength(150)]],
    ownerEmail: ['', [Validators.required, Validators.email, Validators.maxLength(254)]],
    ownerInitialPassword: ['', [Validators.required, Validators.minLength(8), Validators.maxLength(128)]],
  });

  constructor() {
    this.load();
  }

  toggleForm(): void {
    this.showForm.update(value => !value);
    this.error.set(null);
    this.form.reset();
  }

  create(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.error.set(null);
    this.isSaving.set(true);

    this.tenantsService
      .create(this.form.getRawValue())
      .pipe(finalize(() => this.isSaving.set(false)))
      .subscribe({
        next: () => {
          this.toggleForm();
          this.load();
        },
        error: (error: HttpErrorResponse) => this.showError(error),
      });
  }

  changeStatus(tenant: Tenant): void {
  if (tenant.status !== 'Active' && tenant.status !== 'Suspended') {
    return;
  }

  const suspend = tenant.status === 'Active';

  if (suspend && !confirm(`Suspend ${tenant.name}?`)) {
    return;
  }

  this.error.set(null);
  this.isSaving.set(true);

  const request$ = suspend
    ? this.tenantsService.suspend(tenant.id)
    : this.tenantsService.reactivate(tenant.id);

  request$
    .pipe(finalize(() => this.isSaving.set(false)))
    .subscribe({
      next: () => this.load(),
      error: (error: HttpErrorResponse) => this.showError(error),
    });
}

  private load(): void {
    this.isLoading.set(true);
    this.tenantsService
      .list()
      .pipe(finalize(() => this.isLoading.set(false)))
      .subscribe({
        next: tenants => this.tenants.set(tenants),
        error: (error: HttpErrorResponse) => this.showError(error),
      });
  }

  private showError(error: HttpErrorResponse): void {
    this.error.set(error.error?.title ?? 'Request failed. Please try again.');
  }
}
