import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { NotesService } from '../notes.service';

@Component({
  selector: 'app-note-edit',
  standalone: false,
  templateUrl: './note-edit.html',
  styleUrl: './note-edit.css',
})
export class NoteEdit {

  @Input() note: any;

   isSaving = false;

  constructor(public activeModal: NgbActiveModal, private notesService: NotesService) {}

  save() {
    this.isSaving = true;

    this.notesService.update(this.note.id, this.note).subscribe({
      next: () => this.activeModal.close('updated'),
      error: () => this.isSaving = false
    });
  }

}
