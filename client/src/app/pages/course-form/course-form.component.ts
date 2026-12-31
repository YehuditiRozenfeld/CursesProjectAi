import { Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { CourseUpsert } from '../../models/course.model';
import { CourseService } from '../../services/course.service';

@Component({
  selector: 'app-course-form',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './course-form.component.html',
  styleUrl: './course-form.component.css'
})
export class CourseFormComponent implements OnInit {
  courseId: number | null = null;
  isEdit = false;
  loading = false;
  saving = false;
  error = '';

  form: CourseUpsert = {
    name: '',
    description: '',
    teacherName: '',
    dayOfWeek: '',
    startTime: '09:00',
    maxRegistrations: 10
  };

  constructor(
    private route: ActivatedRoute,
    private router: Router,
    private courseService: CourseService
  ) {}

  ngOnInit(): void {
    const idParam = this.route.snapshot.paramMap.get('id');
    if (idParam) {
      this.courseId = Number(idParam);
      this.isEdit = true;
      this.loadCourse(this.courseId);
    }
  }

  loadCourse(id: number): void {
    this.loading = true;
    this.courseService.getCourse(id).subscribe({
      next: (course) => {
        this.form = {
          name: course.name,
          description: course.description ?? '',
          teacherName: course.teacherName,
          dayOfWeek: course.dayOfWeek,
          startTime: course.startTime.substring(0, 5),
          maxRegistrations: course.maxRegistrations
        };
        this.loading = false;
      },
      error: () => {
        this.error = 'שגיאה בטעינת הקורס';
        this.loading = false;
      }
    });
  }

  save(): void {
    this.error = '';
    if (!this.form.name.trim() || !this.form.teacherName.trim() || !this.form.dayOfWeek.trim()) {
      this.error = 'יש למלא שם קורס, שם מורה ויום';
      return;
    }
    if (this.form.maxRegistrations < 1) {
      this.error = 'מספר המקומות חייב להיות גדול מ-0';
      return;
    }

    this.saving = true;
    const payload: CourseUpsert = {
      ...this.form,
      name: this.form.name.trim(),
      teacherName: this.form.teacherName.trim(),
      dayOfWeek: this.form.dayOfWeek.trim(),
      description: this.form.description?.trim() || null
    };

    const request = this.isEdit && this.courseId !== null
      ? this.courseService.updateCourse(this.courseId, payload)
      : this.courseService.createCourse(payload);

    request.subscribe({
      next: (saved) => {
        this.saving = false;
        this.router.navigate(['/courses', saved.id]);
      },
      error: (err: HttpErrorResponse) => {
        this.saving = false;
        this.error = err.error?.message || 'שגיאה בשמירת הקורס';
      }
    });
  }
}
