import { Component, OnInit } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { NotesService } from '../notes.service';
import { Note } from '../note.model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { NoteDelete } from '../note-delete/note-delete';
import { NoteEdit } from '../note-edit/note-edit';

@Component({
  selector: 'app-note-detail',
  standalone: false,
  templateUrl: './note-detail.html',
  styleUrls: ['./note-detail.css']
})
export class NoteDetail implements OnInit {

  note: Note | null = null; // ✅ model property (NOT injected)

  constructor(
    private route: ActivatedRoute,
    private notesService: NotesService,
    private modalService: NgbModal,
    private router: Router
  ) {}

  ngOnInit(): void {
    this.loadNote();
  }

  // ✅ Single source of truth
  loadNote() {
    const id = this.route.snapshot.paramMap.get('id');
    if (!id) return;

    this.notesService.getNoteById(id).subscribe(note => {
      this.note = note;
    });
  }

  // ✏️ Edit modal
  editNote(): void {
    const modalRef = this.modalService.open(NoteEdit, {
      centered: true,
      backdrop: 'static',
      size: 'lg'
    });

    modalRef.componentInstance.note = { ...this.note };

    modalRef.result.then(result => {
      if (result === 'updated') {
        this.loadNote();
      }
    }).catch(() => {});
  }

  // 🗑 Delete modal
  deleteNote(): void {
    if (!this.note) return;

    const modalRef = this.modalService.open(NoteDelete, {
      centered: true,
      backdrop: 'static'
    });

    modalRef.componentInstance.noteId = this.note.id;

    modalRef.result.then(result => {
      if (result === 'deleted') {
        this.router.navigate(['/notes']);
      }
    }).catch(() => {});
  }
}