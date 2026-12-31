
import { Component, inject, signal, output } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { StudentService } from '../../student.service';
import { CreateStudentRequest } from '../../models/student.model';

@Component({
  selector: 'app-student-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './student-form.html',
  styleUrl: './student-form.css'
})
export class StudentForm {

  private readonly studentService = inject(StudentService);

  readonly studentCreated = output<void>();

  readonly isSaving = signal(false);
  readonly errorMessage = signal('');

  readonly newStudent: CreateStudentRequest = {
    name: '',
    dateOfBirth: '',
    address: ''
  };

  addStudent(): void {
    if (this.isSaving()) return;

    this.isSaving.set(true);
    this.errorMessage.set('');

    this.studentService.createStudent(this.newStudent).subscribe({
      next: () => {
        this.newStudent.name = '';
        this.newStudent.dateOfBirth = '';
        this.newStudent.address = '';

        this.isSaving.set(false);
        this.studentCreated.emit();
      },
      error: (error) => {
        console.error('Failed to create student:', error);
        this.errorMessage.set('Unable to add student.');
        this.isSaving.set(false);
      }
    });
  }
}
