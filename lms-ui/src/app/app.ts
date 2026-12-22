import { Component, signal } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { UserSwitcher } from './components/user-switcher/user-switcher';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, UserSwitcher],
  templateUrl: './app.html',
  styleUrl: './app.css',
})
export class App {
  protected readonly title = signal('lms-ui');
}
