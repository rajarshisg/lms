import { Component, inject, OnInit, signal } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { UserService } from '../../services/user';
import { User } from '../../models/user.model';

@Component({
  selector: 'app-user-switcher',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './user-switcher.html',
  styleUrl: './user-switcher.css',
})
export class UserSwitcher implements OnInit {
  protected userService = inject(UserService);
  protected users = signal<User[]>([]);

  ngOnInit() {
    this.userService.getUsers().subscribe((users) => {
      this.users.set(users);
    });
  }

  protected onUserChange(event: Event) {
    const userId = (event.target as HTMLSelectElement).value;
    const found = this.users().find((u) => u.id === userId) ?? null;
    this.userService.selectUser(found);
  }
}
