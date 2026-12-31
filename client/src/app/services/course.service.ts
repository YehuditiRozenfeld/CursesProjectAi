import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import {
  CourseDetail,
  CourseListItem,
  CourseUpsert,
  Registration,
  RegistrationCreate
} from '../models/course.model';

@Injectable({ providedIn: 'root' })
export class CourseService {
  private readonly baseUrl = '/api/courses';

  constructor(private http: HttpClient) {}

  getCourses(search?: string): Observable<CourseListItem[]> {
    let params = new HttpParams();
    if (search && search.trim()) {
      params = params.set('search', search.trim());
    }
    return this.http.get<CourseListItem[]>(this.baseUrl, { params });
  }

  getCourse(id: number): Observable<CourseDetail> {
    return this.http.get<CourseDetail>(`${this.baseUrl}/${id}`);
  }

  createCourse(course: CourseUpsert): Observable<CourseDetail> {
    return this.http.post<CourseDetail>(this.baseUrl, course);
  }

  updateCourse(id: number, course: CourseUpsert): Observable<CourseDetail> {
    return this.http.put<CourseDetail>(`${this.baseUrl}/${id}`, course);
  }

  deleteCourse(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }

  addRegistration(courseId: number, registration: RegistrationCreate): Observable<Registration> {
    return this.http.post<Registration>(`${this.baseUrl}/${courseId}/registrations`, registration);
  }

  deleteRegistration(registrationId: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/registrations/${registrationId}`);
  }
}
