import { Component, Input } from '@angular/core';
import { NgbActiveModal } from '@ng-bootstrap/ng-bootstrap';
import { NotesService } from '../notes.service';

@Component({
  selector: 'app-note-delete',
  standalone: false,
  templateUrl: './note-delete.html',
  styleUrl: './note-delete.css',
})
export class NoteDelete {
@Input() noteId!: string;
  isDeleting = false;

  constructor(
    public activeModal: NgbActiveModal,
    private notesService: NotesService
  ) {}

  confirmDelete() {
    this.isDeleting = true;

    this.notesService.delete(this.noteId).subscribe(() => {
      this.activeModal.close('deleted');
    });
  }
}
