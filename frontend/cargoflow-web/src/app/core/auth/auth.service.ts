import { HttpClient } from "@angular/common/http";
import { Injectable, inject } from "@angular/core";
import { Observable, timeout } from "rxjs";
import { AuthResponse } from "./models/auth-response";
import { LoginRequest } from "./models/login-request";

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = '/api/auth';

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.apiUrl}/login`,
      request
    ).pipe(
      timeout(10_000)
    );;

  }
  refresh(): Observable<AuthResponse> {
  return this.http.post<AuthResponse>(
    `${this.apiUrl}/refresh`,
    null
  ).pipe(
    timeout(10_000)
  );
}

logout(): Observable<void> {
  return this.http.post<void>(
    `${this.apiUrl}/logout`,
    null
  ).pipe(
    timeout(10_000)
  );
}

}