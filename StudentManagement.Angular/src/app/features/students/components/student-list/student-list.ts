
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { StudentService } from '../../student.service';
import {
  Student,
  CreateStudentRequest
} from '../../models/student.model';

import { StudentForm } from '../student-form/student-form';

@Component({
  selector: 'app-student-list',
  standalone: true,
  imports: [FormsModule, StudentForm],
  templateUrl: './student-list.html',
  styleUrl: './student-list.css'
})
export class StudentList implements OnInit {

  private readonly studentService = inject(StudentService);

  readonly students = signal<Student[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');
  readonly operationError = signal('');

  readonly editingStudentId = signal<number | null>(null);

  readonly editStudent: CreateStudentRequest = {
    name: '',
    dateOfBirth: '',
    address: ''
  };

  ngOnInit(): void {
    this.loadStudents();
  }

  loadStudents(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.studentService.getStudents().subscribe({
      next: (data) => {
        this.students.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error(error);
        this.errorMessage.set('Unable to load student records.');
        this.isLoading.set(false);
      }
    });
  }

  startEditing(student: Student): void {
    this.editingStudentId.set(student.id);

    this.editStudent.name = student.name;
    this.editStudent.dateOfBirth = student.dateOfBirth;
    this.editStudent.address = student.address;

    this.operationError.set('');
  }

  cancelEditing(): void {
    this.editingStudentId.set(null);
    this.editStudent.name = '';
    this.editStudent.dateOfBirth = '';
    this.editStudent.address = '';
    this.operationError.set('');
  }

  saveStudent(): void {
    const id = this.editingStudentId();

    if (id === null) return;

    this.studentService.updateStudent(id, this.editStudent).subscribe({
      next: () => {
        this.cancelEditing();
        this.loadStudents();
      },
      error: (error) => {
        console.error(error);
        this.operationError.set('Unable to update student.');
      }
    });
  }

  deleteStudent(student: Student): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete ${student.name}?`
    );

    if (!confirmed) return;

    this.studentService.deleteStudent(student.id).subscribe({
      next: () => {
        if (this.editingStudentId() === student.id) {
          this.cancelEditing();
        }

        this.loadStudents();
      },
      error: (error) => {
        console.error(error);
        this.operationError.set('Unable to delete student.');
      }
    });
  }
}
