import { Component, OnInit, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { SubjectService } from '../../subject.service';
import { Subject, CreateSubjectRequest } from '../../models/subject.model';
import { SubjectForm } from '../subject-form/subject-form';

@Component({
  selector: 'app-subject-list',
  standalone: true,
  imports: [FormsModule, SubjectForm],
  templateUrl: './subject-list.html',
  styleUrl: './subject-list.css'
})
export class SubjectList implements OnInit {
  private readonly subjectService = inject(SubjectService);

  readonly subjects = signal<Subject[]>([]);
  readonly isLoading = signal(true);
  readonly errorMessage = signal('');
  readonly operationError = signal('');

  readonly editingSubjectId = signal<number | null>(null);
  readonly editSubject: CreateSubjectRequest = { name: '' };

  ngOnInit(): void {
    this.loadSubjects();
  }

  loadSubjects(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');

    this.subjectService.getSubjects().subscribe({
      next: (data) => {
        this.subjects.set(data);
        this.isLoading.set(false);
      },
      error: (error) => {
        console.error('Failed to load subjects:', error);
        this.errorMessage.set('Unable to load subjects.');
        this.isLoading.set(false);
      }
    });
  }

  startEditing(subject: Subject): void {
    this.editingSubjectId.set(subject.id);
    this.editSubject.name = subject.name;
    this.operationError.set('');
  }

  cancelEditing(): void {
    this.editingSubjectId.set(null);
    this.editSubject.name = '';
    this.operationError.set('');
  }

  saveSubject(): void {
    const id = this.editingSubjectId();
    if (id === null) return;

    this.subjectService.updateSubject(id, this.editSubject).subscribe({
      next: () => {
        this.cancelEditing();
        this.loadSubjects();
      },
      error: (error) => {
        console.error('Failed to update subject:', error);
        this.operationError.set('Unable to update subject.');
      }
    });
  }

  deleteSubject(subject: Subject): void {
    const confirmed = window.confirm(
      `Are you sure you want to delete ${subject.name}?`
    );

    if (!confirmed) return;

    this.subjectService.deleteSubject(subject.id).subscribe({
      next: () => {
        if (this.editingSubjectId() === subject.id) {
          this.cancelEditing();
        }
        this.loadSubjects();
      },
      error: (error) => {
        console.error('Failed to delete subject:', error);
        this.operationError.set('Unable to delete subject.');
      }
    });
  }
}
