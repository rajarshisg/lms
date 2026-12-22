export interface Enrollment {
  id: string;
  courseId: string;
  userId: string;
  isCompleted: boolean;
  enrolledAt: string;
  completedAt: string | null;
}

export interface CreateEnrollmentRequest {
  courseId: string;
  userId: string;
}
