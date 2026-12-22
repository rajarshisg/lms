import { Component, computed, inject, input, OnInit, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { CourseService } from '../../services/course';
import { AuthService } from '../../services/auth';
import {
  CourseContentItem,
  CourseDetails as CourseDetailsModel,
} from '../../models/course.model';
import { EnrollmentService } from '../../services/enrollment';
import { Enrollment } from '../../models/enrollment.model';
import { ProgressService } from '../../services/progress';
import {
  CourseContentProgress,
  CourseContentProgressStatus,
} from '../../models/progress.model';
import { AddLessonForm } from '../../components/add-lesson-form/add-lesson-form';

@Component({
  selector: 'app-course-details',
  imports: [RouterLink, AddLessonForm],
  templateUrl: './course-details.html',
  styleUrl: './course-details.css',
})
export class CourseDetailsPage implements OnInit {
  private courseService = inject(CourseService);
  private enrollmentService = inject(EnrollmentService);
  private progressService = inject(ProgressService);
  protected authService = inject(AuthService);
  protected course = signal<CourseDetailsModel | null>(null);
  protected enrollment = signal<Enrollment | null>(null);
  protected progresses = signal<CourseContentProgress[]>([]);
  protected activeIndex = signal(0);
  protected showAddLesson = signal(false);

  courseId = input.required<string>();

  protected activeContent = computed<CourseContentItem | null>(() => {
    const contents = this.course()?.contents ?? [];
    return contents[this.activeIndex()] ?? null;
  });

  protected totalDuration = computed(() =>
    (this.course()?.contents ?? []).reduce((sum, item) => sum + item.duration, 0)
  );

  protected nextSequence = computed(
    () => Math.max(0, ...(this.course()?.contents ?? []).map((c) => c.sequenceNumber)) + 1,
  );

  protected completedIds = computed(
    () =>
      new Set(
        this.progresses()
          .filter((p) => p.status === CourseContentProgressStatus.Completed)
          .map((p) => p.courseContentId),
      ),
  );

  protected activeLessonCompleted = computed(() => {
    const lesson = this.activeContent();
    return !!lesson && this.completedIds().has(lesson.id);
  });

  protected allMandatoryCompleted = computed(() => {
    const contents = this.course()?.contents ?? [];
    const mandatory = contents.filter((c) => c.mandatory);
    return (
      mandatory.length > 0 &&
      mandatory.every((c) => this.completedIds().has(c.id))
    );
  });

  protected isLessonCompleted(contentId: string) {
    return this.completedIds().has(contentId);
  }

  ngOnInit() {
    this.courseService.getCourseDetails(this.courseId()).subscribe((course) => {
      this.course.set(course);
      this.activeIndex.set(0);
    });

    this.enrollmentService.getMyEnrollments().subscribe((enrollments) => {
      const match = enrollments.find((e) => e.courseId === this.courseId());
      if (!match) return;

      this.enrollment.set(match);
      this.progressService
        .getMyProgress(this.courseId())
        .subscribe((progresses) => this.progresses.set(progresses));
    });
  }

  protected onLessonCreated(lesson: CourseContentItem) {
    const openLessonId = this.activeContent()?.id;

    this.course.update((course) =>
      course
        ? {
            ...course,
            contents: [...course.contents, lesson].sort(
              (a, b) => a.sequenceNumber - b.sequenceNumber,
            ),
          }
        : course,
    );

    const index = this.course()?.contents.findIndex((c) => c.id === openLessonId) ?? -1;
    this.activeIndex.set(Math.max(0, index));
    this.showAddLesson.set(false);
  }

  protected selectLesson(index: number) {
    this.activeIndex.set(index);
  }

  protected prevLesson() {
    if (this.activeIndex() > 0) {
      this.activeIndex.update((i) => i - 1);
    }
  }

  protected nextLesson() {
    const total = this.course()?.contents.length ?? 0;
    if (this.activeIndex() < total - 1) {
      this.activeIndex.update((i) => i + 1);
    }
  }

  protected enroll() {
    this.enrollmentService.enroll({ courseId: this.courseId() }).subscribe((enrollment) => {
      this.enrollment.set(enrollment);
    });
  }

  protected unenroll() {
    const current = this.enrollment();
    if (!current) return;

    this.enrollmentService.unenroll(current.id).subscribe(() => {
      this.enrollment.set(null);
      this.progresses.set([]);
    });
  }

  protected markCurrentAsComplete() {
    const enrollment = this.enrollment();
    const lesson = this.activeContent();
    if (!enrollment || !lesson || this.activeLessonCompleted()) return;

    const status = CourseContentProgressStatus.Completed;
    const existing = this.progresses().find((p) => p.courseContentId === lesson.id);
    if (existing) {
      this.progressService.updateProgress(existing.id, { status }).subscribe((updated) => {
        this.progresses.update((list) => list.map((p) => (p.id === updated.id ? updated : p)));
      });
    } else {
      this.progressService
        .createProgress({ courseContentId: lesson.id, enrollmentId: enrollment.id, status })
        .subscribe((created) => {
          this.progresses.update((list) => [...list, created]);
        });
    }
  }

  protected completeCourse() {
    const current = this.enrollment();
    if (!current || current.isCompleted || !this.allMandatoryCompleted()) return;

    this.enrollmentService.completeCourse(current.id).subscribe((updated) => {
      this.enrollment.set(updated);
    });
  }
}
