import { Component, OnInit} from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { NotesService } from '../notes.service';

@Component({
  selector: 'app-note-create',
  standalone: false,
  templateUrl: './note-create.html',
  styleUrl: './note-create.css',
})
export class NoteCreate implements OnInit{
   noteForm!: FormGroup;
  submitting = false;

  constructor(
    private fb: FormBuilder,
    private notesService: NotesService,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.noteForm = this.fb.group({
      title: ['', Validators.required],
      content: ['', Validators.required]
    });
  }

  submit(): void {
    if (this.noteForm.invalid) {
      this.noteForm.markAllAsTouched();
      return;
    }

    this.submitting = true;

    this.notesService.createNote(this.noteForm.value).subscribe({
      next: () => this.router.navigate(['/notes']),
      error: () => this.submitting = false
    });
  }
}
