import { HttpClient } from '@angular/common/http';
import { computed, inject, Injectable, signal } from '@angular/core';
import { config } from '../../config';
import { User, UserRole } from '../models/user.model';

@Injectable({
  providedIn: 'root',
})
export class UserService {
  private http = inject(HttpClient);
  private readonly _selectedUser = signal<User | null>(null);

  readonly selectedUser = this._selectedUser.asReadonly();
  readonly isAdmin = computed(() => this._selectedUser()?.role === UserRole.Admin);

  getUsers() {
    return this.http.get<User[]>(`${config.apiUrl}/api/User`);
  }

  selectUser(user: User | null) {
    this._selectedUser.set(user);
  }
}
