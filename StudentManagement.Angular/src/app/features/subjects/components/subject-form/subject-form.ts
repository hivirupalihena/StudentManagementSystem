import { Component, inject, output, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';

import { SubjectService } from '../../subject.service';
import { CreateSubjectRequest } from '../../models/subject.model';

@Component({
  selector: 'app-subject-form',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './subject-form.html',
  styleUrl: './subject-form.css'
})
export class SubjectForm {
  private readonly subjectService = inject(SubjectService);

  readonly subjectCreated = output<void>();
  readonly isSaving = signal(false);
  readonly errorMessage = signal('');

  readonly newSubject: CreateSubjectRequest = { name: '' };

  addSubject(): void {
    if (this.isSaving()) return;

    this.isSaving.set(true);
    this.errorMessage.set('');

    this.subjectService.createSubject(this.newSubject).subscribe({
      next: () => {
        this.newSubject.name = '';
        this.isSaving.set(false);
        this.subjectCreated.emit();
      },
      error: (error) => {
        console.error('Failed to create subject:', error);
        this.errorMessage.set('Unable to add subject.');
        this.isSaving.set(false);
      }
    });
  }
}
