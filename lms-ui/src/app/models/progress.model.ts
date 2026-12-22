export enum CourseContentProgressStatus {
  NotStarted = 0,
  InProgress = 1,
  Completed = 2,
}

export interface CourseContentProgress {
  id: string;
  courseContentId: string;
  enrollmentId: string;
  status: CourseContentProgressStatus;
  createdAt: string;
  updatedAt: string;
  completedAt: string | null;
}

export interface SaveCourseContentProgressRequest {
  courseContentId: string;
  enrollmentId: string;
  status: CourseContentProgressStatus;
}
