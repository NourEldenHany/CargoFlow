import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';

export interface Tenant {
  id: string;
  name: string;
  slug: string;
  ownerName: string | null;
  usersCount: number;
  status: 'Pending' | 'Active' | 'Suspended' | 'Closed';
}

export interface CreateTenantRequest {
  companyName: string;
  slug: string;
  ownerDisplayName: string;
  ownerEmail: string;
  ownerInitialPassword: string;
}

@Injectable({ providedIn: 'root' })
export class TenantsService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/platform/tenants';

  list() {
    return this.http.get<Tenant[]>(this.apiUrl);
  }

  create(request: CreateTenantRequest) {
    return this.http.post(this.apiUrl, request);
  }

  suspend(id: string) {
    return this.http.post<void>(`${this.apiUrl}/${id}/suspend`, null);
  }

  reactivate(id: string) {
    return this.http.post<void>(`${this.apiUrl}/${id}/reactivate`, null);
  }
}
