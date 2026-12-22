import { Routes } from '@angular/router';
import { CourseList } from './pages/course-list/course-list';
import { CourseDetailsPage } from './pages/course-details/course-details';
import { MyCourses } from './pages/my-courses/my-courses';
import { ManageCourses } from './pages/manage-courses/manage-courses';

export const routes: Routes = [
  { path: '', redirectTo: 'courses', pathMatch: 'full' },
  { path: 'courses', component: CourseList },
  { path: 'courses/:courseId', component: CourseDetailsPage },
  { path: 'my-courses', component: MyCourses },
  { path: 'manage-courses', component: ManageCourses },
];
