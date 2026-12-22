import { Component, computed, effect, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CourseService } from '../../services/course';
import { EnrollmentService } from '../../services/enrollment';
import { UserService } from '../../services/user';
import { CourseListItem } from '../../models/course.model';
import { Enrollment } from '../../models/enrollment.model';

interface MyCourseItem {
  enrollment: Enrollment;
  course: CourseListItem;
}

@Component({
  selector: 'app-my-courses',
  imports: [RouterLink],
  templateUrl: './my-courses.html',
  styleUrl: './my-courses.css',
})
export class MyCourses implements OnInit {
  protected courseService = inject(CourseService);
  protected enrollmentService = inject(EnrollmentService);
  protected userService = inject(UserService);

  protected courses = signal<CourseListItem[]>([]);
  protected enrollments = signal<Enrollment[]>([]);

  protected myCourses = computed<MyCourseItem[]>(() => {
    const byId = new Map(this.courses().map((c) => [c.id, c]));
    return this.enrollments().flatMap((enrollment) => {
      const course = byId.get(enrollment.courseId);
      return course ? [{ enrollment, course }] : [];
    });
  });

  ngOnInit() {
    this.courseService.getCourses().subscribe((courses) => {
      this.courses.set(courses);
    });
  }

  constructor() {
    effect(() => {
      const user = this.userService.selectedUser();
      if (!user) {
        this.enrollments.set([]);
        return;
      }

      this.enrollmentService.getEnrollmentsForUser(user.id).subscribe((enrollments) => {
        this.enrollments.set(enrollments);
      });
    });
  }
}
