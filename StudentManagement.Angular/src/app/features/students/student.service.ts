
import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../../core/auth/msal-config';

import {
  Student,
  CreateStudentRequest
} from './models/student.model';

@Injectable({
  providedIn: 'root'
})
export class StudentService {

  private readonly http = inject(HttpClient);

  getStudents(): Observable<Student[]> {
    return this.http.get<Student[]>(
      `${API_BASE_URL}/Student`
    );
  }
  createStudent(request: CreateStudentRequest): Observable<Student> {
    return this.http.post<Student>(
      `${API_BASE_URL}/Student`,
      request
    );
  }
  updateStudent(
    id: number,
    request: CreateStudentRequest
  ): Observable<Student> {
    return this.http.put<Student>(
      `${API_BASE_URL}/Student/${id}`,
      request
    );
  }

  deleteStudent(id: number): Observable<void> {
    return this.http.delete<void>(
      `${API_BASE_URL}/Student/${id}`
    );
  }
}
