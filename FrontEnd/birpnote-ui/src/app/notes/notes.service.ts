import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, tap  } from 'rxjs';
import { Note } from './note.model';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';
import { NoteDelete } from './note-delete/note-delete';
import { NoteEdit } from './note-edit/note-edit';

@Injectable({
  providedIn: 'root'
})
export class NotesService {

  private apiUrl = 'https://localhost:7161/api/notes';

  constructor(private http: HttpClient) {}

  getNotes(): Observable<any[]> {
    console.log('Calling GET /notes API');
    return this.http.get<Note[]>(this.apiUrl);
  }

  getNoteById(id: string): Observable<Note> {
    return this.http.get<Note>(`${this.apiUrl}/${id}`);
  }

  createNote(note: { title: string; content: string }) {
    return this.http.post<Note>(this.apiUrl, note);
  }

  update(id: string, data: any) {
    return this.http.put<Note>(`${this.apiUrl}/${id}`, data);
  }

  delete(id: string) {
    return this.http.delete(`${this.apiUrl}/${id}`);
  }

}
