import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../../core/auth/msal-config';
import {
  Subject,
  CreateSubjectRequest
} from './models/subject.model';

@Injectable({
  providedIn: 'root'
})
export class SubjectService {
  private readonly http = inject(HttpClient);

  getSubjects(): Observable<Subject[]> {
    return this.http.get<Subject[]>(`${API_BASE_URL}/Subject`);
  }

  createSubject(request: CreateSubjectRequest): Observable<Subject> {
    return this.http.post<Subject>(`${API_BASE_URL}/Subject`, request);
  }

  updateSubject(id: number, request: CreateSubjectRequest): Observable<Subject> {
    return this.http.put<Subject>(`${API_BASE_URL}/Subject/${id}`, request);
  }

  deleteSubject(id: number): Observable<void> {
    return this.http.delete<void>(`${API_BASE_URL}/Subject/${id}`);
  }
}
