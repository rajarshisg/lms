import { Component, computed, inject, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CourseService } from '../../services/course';
import { EnrollmentService } from '../../services/enrollment';
import { CourseListItem } from '../../models/course.model';
import { Enrollment } from '../../models/enrollment.model';

@Component({
  selector: 'app-course-list',
  imports: [RouterLink],
  templateUrl: './course-list.html',
})
export class CourseList implements OnInit {
  private courseService = inject(CourseService);
  private enrollmentService = inject(EnrollmentService);

  protected courses = signal<CourseListItem[]>([]);
  protected enrollments = signal<Enrollment[]>([]);

  protected enrolledIds = computed(() => new Set(this.enrollments().map((e) => e.courseId)));
  protected completedIds = computed(
    () => new Set(this.enrollments().filter((e) => e.isCompleted).map((e) => e.courseId)),
  );

  ngOnInit() {
    this.courseService.getCourses().subscribe((courses) => this.courses.set(courses));
    this.enrollmentService
      .getMyEnrollments()
      .subscribe((enrollments) => this.enrollments.set(enrollments));
  }

  protected isEnrolled(courseId: string) {
    return this.enrolledIds().has(courseId);
  }

  protected isCompleted(courseId: string) {
    return this.completedIds().has(courseId);
  }
}
