import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../../core/auth/msal-config';
import { Enrollment } from './models/enrollment.model';

@Injectable({
  providedIn: 'root'
})
export class EnrollmentService {
  private readonly http = inject(HttpClient);

  getStudentEnrollments(studentId: number): Observable<Enrollment[]> {
    return this.http.get<Enrollment[]>(
      `${API_BASE_URL}/students/${studentId}/subjects`
    );
  }

  assignSubject(studentId: number, subjectId: number): Observable<string> {
    return this.http.post(
      `${API_BASE_URL}/students/${studentId}/subjects/${subjectId}`,
      {},
      { responseType: 'text' }
    );
  }

  unassignSubject(studentId: number, subjectId: number): Observable<void> {
    return this.http.delete<void>(
      `${API_BASE_URL}/students/${studentId}/subjects/${subjectId}`
    );
  }
}
