import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { CourseContentItem, CourseDetails, CourseListItem, CreateCourseContentRequest, CreateCourseRequest } from '../models/course.model';
import { config } from '../../config';

@Injectable({
  providedIn: 'root',
})
export class CourseService {
  private http = inject(HttpClient);

  getCourses() {
    return this.http.get<CourseListItem[]>(`${config.apiUrl}/api/Course`);
  }

  getCourseDetails(courseId: string) {
    return this.http.get<CourseDetails>(`${config.apiUrl}/api/Course/${courseId}`);
  }

  createCourse(course: CreateCourseRequest) {
    return this.http.post<CourseListItem>(`${config.apiUrl}/api/Course`, course);
  }

  createCourseContent(courseContent: CreateCourseContentRequest) {
    return this.http.post<CourseContentItem>(`${config.apiUrl}/api/CourseContent`, courseContent);
  }
}
