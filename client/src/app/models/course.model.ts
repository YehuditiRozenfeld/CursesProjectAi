export interface CourseListItem {
  id: number;
  name: string;
  description: string | null;
  teacherName: string;
  dayOfWeek: string;
  startTime: string;
  maxRegistrations: number;
  registeredCount: number;
  isFull: boolean;
}

export interface Registration {
  id: number;
  courseId: number;
  fullName: string;
  phone: string;
  note: string | null;
  registeredAt: string;
}

export interface CourseDetail extends CourseListItem {
  registrations: Registration[];
}

export interface CourseUpsert {
  name: string;
  description: string | null;
  teacherName: string;
  dayOfWeek: string;
  startTime: string;
  maxRegistrations: number;
}

export interface RegistrationCreate {
  fullName: string;
  phone: string;
  note: string | null;
}
