import { HttpClient } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { config } from '../../config';
import { CreateEnrollmentRequest, Enrollment } from '../models/enrollment.model';

@Injectable({
  providedIn: 'root',
})
export class EnrollmentService {
  private http = inject(HttpClient);

  getEnrollmentsForUser(userId: string) {
    return this.http.get<Enrollment[]>(`${config.apiUrl}/api/CourseEnrollment/user/${userId}`);
  }

  enroll(request: CreateEnrollmentRequest) {
    return this.http.post<Enrollment>(`${config.apiUrl}/api/CourseEnrollment`, request);
  }

  completeCourse(enrollmentId: string) {
    return this.http.post<Enrollment>(
      `${config.apiUrl}/api/CourseEnrollment/${enrollmentId}/complete`,
      {},
    );
  }

  unenroll(enrollmentId: string) {
    return this.http.delete<void>(`${config.apiUrl}/api/CourseEnrollment/${enrollmentId}`);
  }
}
