import { Routes } from '@angular/router';
import { adminGuard, authGuard, guestGuard } from './auth/auth.guards';
import { CourseList } from './pages/course-list/course-list';
import { CourseDetailsPage } from './pages/course-details/course-details';
import { Login } from './pages/login/login';
import { MyCourses } from './pages/my-courses/my-courses';
import { ManageCourses } from './pages/manage-courses/manage-courses';

export const routes: Routes = [
  { path: '', redirectTo: 'courses', pathMatch: 'full' },
  { path: 'login', component: Login, canActivate: [guestGuard] },
  { path: 'courses', component: CourseList, canActivate: [authGuard] },
  { path: 'courses/:courseId', component: CourseDetailsPage, canActivate: [authGuard] },
  { path: 'my-courses', component: MyCourses, canActivate: [authGuard] },
  { path: 'manage-courses', component: ManageCourses, canActivate: [authGuard, adminGuard] },
  { path: '**', redirectTo: 'courses' },
];
