import { HttpClient } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { Observable, tap } from 'rxjs';
import { environment } from '../../environments/environment';
import { AuthState, LoginRequest, LoginResponse, UserProfile } from './auth.models';

@Injectable({
  providedIn: 'root'
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);
  private readonly tokenKey = 'hr_auth_token';
  private readonly userKey = 'hr_auth_user';
  private readonly state = signal<AuthState>(this.loadState());

  readonly token = computed(() => this.state().token);
  readonly user = computed(() => this.state().user);
  readonly isAuthenticated = computed(() => Boolean(this.state().token));

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${environment.apiUrl}/api/auth/login`, request).pipe(
      tap((response) => this.setSession(response.token, response.user))
    );
  }

  loadProfile(): Observable<UserProfile> {
    return this.http.get<UserProfile>(`${environment.apiUrl}/api/auth/me`).pipe(
      tap((user) => this.setSession(this.state().token, user))
    );
  }

  logout(): void {
    this.clearSession();
    void this.router.navigateByUrl('/login');
  }

  private setSession(token: string | null, user: UserProfile): void {
    this.state.set({ token, user });

    if (typeof localStorage === 'undefined') {
      return;
    }

    if (token) {
      localStorage.setItem(this.tokenKey, token);
    }

    localStorage.setItem(this.userKey, JSON.stringify(user));
  }

  private clearSession(): void {
    this.state.set({ token: null, user: null });

    if (typeof localStorage === 'undefined') {
      return;
    }

    localStorage.removeItem(this.tokenKey);
    localStorage.removeItem(this.userKey);
  }

  private loadState(): AuthState {
    if (typeof localStorage === 'undefined') {
      return { token: null, user: null };
    }

    const token = localStorage.getItem(this.tokenKey);
    const userJson = localStorage.getItem(this.userKey);

    if (!token || !userJson) {
      return { token: null, user: null };
    }

    try {
      return {
        token,
        user: JSON.parse(userJson) as UserProfile
      };
    } catch {
      localStorage.removeItem(this.tokenKey);
      localStorage.removeItem(this.userKey);
      return { token: null, user: null };
    }
  }
}

