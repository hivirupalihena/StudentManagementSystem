import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import { MsalService } from '@azure/msal-angular';
import { FormsModule } from '@angular/forms';

import { StudentService } from '../../features/students/student.service';

import {
  CreateStudentRequest
} from '../../features/students/models/student.model';

import { StudentList } from '../../features/students/components/student-list/student-list';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [FormsModule, StudentList],
  templateUrl: './dashboard.html'
})
export class Dashboard {

  private readonly msalService = inject(MsalService);
  private readonly router = inject(Router);
  private readonly studentService = inject(StudentService);

  readonly account =
    this.msalService.instance.getActiveAccount() ??
    this.msalService.instance.getAllAccounts()[0] ??
    null;

  // Add Student form
  readonly newStudent: CreateStudentRequest = {
    name: '',
    dateOfBirth: '',
    address: ''
  };

  readonly isSaving = signal(false);
  readonly saveError = signal('');

  addStudent(): void {
    this.isSaving.set(true);
    this.saveError.set('');

    this.studentService.createStudent(this.newStudent).subscribe({
      next: () => {
        this.newStudent.name = '';
        this.newStudent.dateOfBirth = '';
        this.newStudent.address = '';

        this.isSaving.set(false);
      },
      error: (error) => {
        console.error('Failed to create student:', error);

        this.saveError.set('Unable to add student.');
        this.isSaving.set(false);
      }
    });
  }

  logout(): void {
    this.msalService.logoutPopup({
      account: this.account ?? undefined,
      postLogoutRedirectUri: 'http://localhost:4200/redirect',
      mainWindowRedirectUri: 'http://localhost:4200/'
    }).subscribe({
      next: () => {
        this.router.navigateByUrl('/');
      },
      error: (error) => {
        console.error('Logout failed:', error);
      }
    });
  }
}
