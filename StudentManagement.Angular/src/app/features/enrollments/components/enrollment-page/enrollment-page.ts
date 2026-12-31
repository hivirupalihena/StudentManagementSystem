import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { DatePipe } from '@angular/common';

import { StudentService } from '../../../students/student.service';
import { SubjectService } from '../../../subjects/subject.service';
import { EnrollmentService } from '../../enrollment.service';

import { Student } from '../../../students/models/student.model';
import { Subject } from '../../../subjects/models/subject.model';
import { Enrollment } from '../../models/enrollment.model';

@Component({
  selector: 'app-enrollment-page',
  standalone: true,
  imports: [FormsModule, DatePipe],
  templateUrl: './enrollment-page.html',
  styleUrl: './enrollment-page.css'
})
export class EnrollmentPage implements OnInit {
  private readonly studentService = inject(StudentService);
  private readonly subjectService = inject(SubjectService);
  private readonly enrollmentService = inject(EnrollmentService);

  readonly students = signal<Student[]>([]);
  readonly subjects = signal<Subject[]>([]);
  readonly enrollments = signal<Enrollment[]>([]);

  readonly isLoading = signal(false);
  readonly errorMessage = signal('');
  readonly operationMessage = signal('');

  selectedStudentId: number | null = null;
  selectedSubjectId: number | null = null;

  ngOnInit(): void {
    this.loadStudents();
    this.loadSubjects();
  }

  loadStudents(): void {
    this.studentService.getStudents().subscribe({
      next: (data) => this.students.set(data),
      error: (error) => {
        console.error('Failed to load students:', error);
        this.errorMessage.set('Unable to load students.');
      }
    });
  }

  loadSubjects(): void {
    this.subjectService.getSubjects().subscribe({
      next: (data) => this.subjects.set(data),
      error: (error) => {
        console.error('Failed to load subjects:', error);
        this.errorMessage.set('Unable to load subjects.');
      }
    });
  }

  onStudentChanged(studentId: number | null): void {
    this.selectedStudentId = studentId;
    this.enrollments.set([]);
    this.operationMessage.set('');
    this.errorMessage.set('');

    if (studentId === null) return;

    this.loadEnrollments();
  }

  loadEnrollments(): void {
    const studentId = this.selectedStudentId;

    if (studentId === null) return;

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.enrollmentService.getStudentEnrollments(studentId).subscribe({
      next: (data) => {
        this.enrollments.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load enrollments:', error);
        this.errorMessage.set('Unable to load enrollments.');
        this.isLoading.set(false);
      }
    });
  }

  assignSubject(): void {
    const studentId = this.selectedStudentId;
    const subjectId = this.selectedSubjectId;

    if (studentId === null || subjectId === null) return;

    this.operationMessage.set('');
    this.errorMessage.set('');

    this.enrollmentService.assignSubject(studentId, subjectId).subscribe({
      next: () => {
        this.selectedSubjectId = null;
        this.operationMessage.set('Subject assigned successfully.');
        this.loadEnrollments();
      },
      error: (error) => {
        console.error('Failed to assign subject:', error);
        this.errorMessage.set(
          error.error || 'Unable to assign subject.'
        );
      }
    });
  }

  unassignSubject(enrollment: Enrollment): void {
    const confirmed = window.confirm(
      `Remove ${enrollment.subjectName} from ${enrollment.studentName}?`
    );

    if (!confirmed) return;

    this.operationMessage.set('');
    this.errorMessage.set('');

    this.enrollmentService.unassignSubject(
      enrollment.studentId,
      enrollment.subjectId
    ).subscribe({
      next: () => {
        this.operationMessage.set('Subject unassigned successfully.');
        this.loadEnrollments();
      },
      error: (error) => {
        console.error('Failed to unassign subject:', error);
        this.errorMessage.set(
          error.error || 'Unable to unassign subject.'
        );
      }
    });
  }
}
