export interface CourseListItem {
  id: string;
  title: string;
  description: string;
  createdAt: string;
  updatedAt: string;
}

export interface CourseContentItem {
  id: string;
  title: string;
  content: string;
  duration: number;
  mandatory: boolean;
  sequenceNumber: number;
  createdAt: string;
  updatedAt: string;
}

export interface CourseDetails extends CourseListItem {
  contents: CourseContentItem[];
}

export interface CreateCourseRequest {
  title: string;
  description: string;
}

export interface CreateCourseContentRequest {
  courseId: string;
  title: string;
  content: string;
  duration: number;
  mandatory: boolean;
  sequenceNumber: number;
}
