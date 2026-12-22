import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { config } from '../../config';
import {
  CourseContentProgress,
  CreateCourseContentProgressRequest,
  UpdateCourseContentProgressRequest,
} from '../models/progress.model';

@Injectable({
  providedIn: 'root',
})
export class ProgressService {
  private http = inject(HttpClient);

  getMyProgress(courseId: string) {
    return this.http.get<CourseContentProgress[]>(
      `${config.apiUrl}/api/CourseContentProgress/me/course/${courseId}`,
    );
  }

  createProgress(request: CreateCourseContentProgressRequest) {
    return this.http.post<CourseContentProgress>(
      `${config.apiUrl}/api/CourseContentProgress`,
      request,
    );
  }

  updateProgress(progressId: string, request: UpdateCourseContentProgressRequest) {
    return this.http.put<CourseContentProgress>(
      `${config.apiUrl}/api/CourseContentProgress/${progressId}`,
      request,
    );
  }
}
