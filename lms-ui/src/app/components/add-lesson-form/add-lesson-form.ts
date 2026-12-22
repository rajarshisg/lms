import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, OnInit, output, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { CourseContentItem } from '../../models/course.model';
import { CourseService } from '../../services/course';

@Component({
  selector: 'app-add-lesson-form',
  imports: [ReactiveFormsModule],
  templateUrl: './add-lesson-form.html',
  styleUrl: './add-lesson-form.css',
})
export class AddLessonForm implements OnInit {
  private fb = inject(FormBuilder);
  private courseService = inject(CourseService);

  courseId = input.required<string>();
  nextSequence = input.required<number>();

  created = output<CourseContentItem>();
  cancelled = output<void>();

  protected saving = signal(false);
  protected errorMessage = signal<string | null>(null);

  protected lessonForm = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.pattern(/\S/)]],
    content: ['', [Validators.required, Validators.pattern(/\S/)]],
    duration: [10, [Validators.required, Validators.min(1), Validators.pattern(/^\d+$/)]],
    sequenceNumber: [1, [Validators.required, Validators.min(1), Validators.pattern(/^\d+$/)]],
    mandatory: [true],
  });

  ngOnInit() {
    this.lessonForm.patchValue({ sequenceNumber: this.nextSequence() });
  }

  protected save() {
    if (this.lessonForm.invalid || this.saving()) return;

    this.saving.set(true);
    this.errorMessage.set(null);

    this.courseService
      .createCourseContent({ courseId: this.courseId(), ...this.lessonForm.getRawValue() })
      .subscribe({
        next: (lesson) => this.created.emit(lesson),
        error: (err: HttpErrorResponse) => {
          this.saving.set(false);
          this.errorMessage.set(
            typeof err.error === 'string' ? err.error : 'Could not add the lesson. Try again.',
          );
        },
      });
  }
}
