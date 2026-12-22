import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { CourseService } from '../../services/course';
import { UserService } from '../../services/user';

@Component({
  selector: 'app-manage-courses',
  imports: [RouterLink, ReactiveFormsModule],
  templateUrl: './manage-courses.html',
  styleUrl: './manage-courses.css',
})
export class ManageCourses {
  private fb = inject(FormBuilder);
  private router = inject(Router);
  private courseService = inject(CourseService);
  protected userService = inject(UserService);

  protected saving = signal(false);
  protected errorMessage = signal<string | null>(null);

  protected createForm = this.fb.nonNullable.group({
    title: ['', [Validators.required, Validators.pattern(/\S/)]],
    description: ['', [Validators.required, Validators.pattern(/\S/)]],
  });

  protected createCourse() {
    if (this.createForm.invalid || this.saving()) return;

    this.saving.set(true);
    this.errorMessage.set(null);

    this.courseService.createCourse(this.createForm.getRawValue()).subscribe({
      next: (created) => this.router.navigate(['/courses', created.id]),
      error: (err: HttpErrorResponse) => {
        this.saving.set(false);
        this.errorMessage.set(
          typeof err.error === 'string' ? err.error : 'Could not create the course. Try again.',
        );
      },
    });
  }
}
