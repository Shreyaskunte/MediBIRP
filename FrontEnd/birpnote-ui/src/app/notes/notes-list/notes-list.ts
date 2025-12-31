import { Component, OnInit } from '@angular/core';
import { NotesService } from '../notes.service';
import { Note } from '../note.model';
import { Observable } from 'rxjs';
import { Router } from '@angular/router';

@Component({
  selector: 'app-notes-list',
  standalone: false,
  templateUrl: './notes-list.html',
  styleUrl: './notes-list.css',
})
export class NotesList implements OnInit {
  notes$!: Observable<Note[]>;

  constructor(private notesService: NotesService,private router: Router) {}

  ngOnInit(): void {
    console.log('NotesListComponent initialized');
    this.notes$ = this.notesService.getNotes();
  }
  openNote(id: string) {
    this.router.navigate(['/notes', id]);
  }
}
