import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { config } from '../../config';
import {
  CourseContentProgress,
  SaveCourseContentProgressRequest,
} from '../models/progress.model';

@Injectable({
  providedIn: 'root',
})
export class ProgressService {
  private http = inject(HttpClient);

  getProgressForUserCourse(userId: string, courseId: string) {
    return this.http.get<CourseContentProgress[]>(
      `${config.apiUrl}/api/CourseContentProgress/user/${userId}/course/${courseId}`,
    );
  }

  createProgress(request: SaveCourseContentProgressRequest) {
    return this.http.post<CourseContentProgress>(
      `${config.apiUrl}/api/CourseContentProgress`,
      request,
    );
  }

  updateProgress(progressId: string, request: SaveCourseContentProgressRequest) {
    return this.http.put<CourseContentProgress>(
      `${config.apiUrl}/api/CourseContentProgress/${progressId}`,
      request,
    );
  }
}
