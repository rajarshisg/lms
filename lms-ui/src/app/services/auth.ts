import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { catchError, Observable, of, switchMap, tap } from 'rxjs';
import { config } from '../../config';
import { LoginRequest, LoginResponse } from '../models/auth.model';
import { User, UserRole } from '../models/user.model';

const TOKEN_KEY = 'devlearn.token';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private readonly _token = signal<string | null>(localStorage.getItem(TOKEN_KEY));
  private readonly _currentUser = signal<User | null>(null);

  readonly token = this._token.asReadonly();
  readonly currentUser = this._currentUser.asReadonly();
  readonly isAdmin = computed(() => this._currentUser()?.role === UserRole.Admin);

  login(request: LoginRequest): Observable<User> {
    return this.http.post<LoginResponse>(`${config.apiUrl}/api/Auth/login`, request).pipe(
      tap(({ token }) => this.setToken(token)),
      switchMap(() => this.loadCurrentUser()),
    );
  }

  logout() {
    this.setToken(null);
    this._currentUser.set(null);
  }

  // Runs once at startup so a page refresh keeps the user logged in
  restoreSession(): Observable<User | null> {
    if (!this._token()) return of(null);

    return this.loadCurrentUser().pipe(
      catchError((err: HttpErrorResponse) => {
        if (err.status === 401) this.logout();
        return of(null);
      }),
    );
  }

  private loadCurrentUser() {
    return this.http
      .get<User>(`${config.apiUrl}/api/Auth/me`)
      .pipe(tap((user) => this._currentUser.set(user)));
  }

  private setToken(token: string | null) {
    this._token.set(token);
    if (token) {
      localStorage.setItem(TOKEN_KEY, token);
    } else {
      localStorage.removeItem(TOKEN_KEY);
    }
  }
}
