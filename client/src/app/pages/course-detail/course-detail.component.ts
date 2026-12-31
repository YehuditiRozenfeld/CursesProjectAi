import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { CourseDetail } from '../../models/course.model';
import { CourseService } from '../../services/course.service';

@Component({
  selector: 'app-course-detail',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './course-detail.component.html',
  styleUrl: './course-detail.component.css'
})
export class CourseDetailComponent implements OnInit {
  course: CourseDetail | null = null;
  loading = false;
  error = '';
  actionError = '';
  actionMessage = '';

  newRegistration = { fullName: '', phone: '', note: '' };
  submitting = false;

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private courseService: CourseService
  ) {}

  ngOnInit(): void {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    this.loadCourse(id);
  }

  private get courseId(): number {
    return Number(this.route.snapshot.paramMap.get('id'));
  }

  loadCourse(id: number): void {
    this.loading = true;
    this.error = '';
    this.courseService.getCourse(id).subscribe({
      next: (data) => {
        this.course = data;
        this.loading = false;
      },
      error: () => {
        this.error = 'שגיאה בטעינת הקורס';
        this.loading = false;
      }
    });
  }

  addRegistration(): void {
    if (!this.course) return;
    this.actionError = '';
    this.actionMessage = '';

    if (!this.newRegistration.fullName.trim() || !this.newRegistration.phone.trim()) {
      this.actionError = 'יש למלא שם מלא וטלפון';
      return;
    }

    this.submitting = true;
    this.courseService.addRegistration(this.course.id, {
      fullName: this.newRegistration.fullName,
      phone: this.newRegistration.phone,
      note: this.newRegistration.note || null
    }).subscribe({
      next: () => {
        this.submitting = false;
        this.newRegistration = { fullName: '', phone: '', note: '' };
        this.actionMessage = 'הנרשמת נוספה בהצלחה';
        this.loadCourse(this.course!.id);
      },
      error: (err: HttpErrorResponse) => {
        this.submitting = false;
        this.actionError = err.error?.message || 'שגיאה בהוספת נרשמת';
      }
    });
  }

  deleteRegistration(registrationId: number, fullName: string): void {
    if (!confirm(`למחוק את הנרשמת "${fullName}"?`)) return;
    this.actionError = '';
    this.actionMessage = '';

    this.courseService.deleteRegistration(registrationId).subscribe({
      next: () => {
        this.actionMessage = 'הנרשמת נמחקה בהצלחה';
        this.loadCourse(this.courseId);
      },
      error: () => {
        this.actionError = 'שגיאה במחיקת הנרשמת';
      }
    });
  }

  deleteCourse(): void {
    if (!this.course) return;
    if (!confirm(`למחוק את הקורס "${this.course.name}" ואת כל הנרשמות שלו?`)) return;

    this.courseService.deleteCourse(this.course.id).subscribe({
      next: () => this.router.navigate(['/courses']),
      error: () => {
        this.actionError = 'שגיאה במחיקת הקורס';
      }
    });
  }
}
