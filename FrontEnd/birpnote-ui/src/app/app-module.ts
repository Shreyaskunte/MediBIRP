import { NgModule, provideBrowserGlobalErrorListeners, provideZonelessChangeDetection } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { ReactiveFormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { HTTP_INTERCEPTORS } from '@angular/common/http';
import { AuthInterceptor } from './auth/auth-interceptor';
import { AppRoutingModule } from './app-routing-module';
import { AppComponent } from './app.component';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { NotesList } from './notes/notes-list/notes-list';
import { CommonModule } from '@angular/common';
import { Home } from './home/home';
import { Navbar } from './layout/navbar/navbar';
import { Dashboard } from './dashboard/dashboard';
import { NoteDetail } from './notes/note-detail/note-detail';
import { NoteCreate } from './notes/note-create/note-create';
import { NgbModule } from '@ng-bootstrap/ng-bootstrap';
import { NoteEdit } from './notes/note-edit/note-edit';
import { NoteDelete } from './notes/note-delete/note-delete';
import { FormsModule } from '@angular/forms';


@NgModule({
  declarations: [
    AppComponent,
    Login,
    Register,
    NotesList,
    Home,
    Navbar,
    Dashboard,
    NoteDetail,
    NoteCreate,
    NoteEdit,
    NoteDelete
  ],
  imports: [
    NgbModule,
    FormsModule,           // for ngModel
    BrowserModule,
    CommonModule,
    AppRoutingModule,
    ReactiveFormsModule,
    HttpClientModule
  ],
  providers: [
    provideBrowserGlobalErrorListeners(),
    //provideZonelessChangeDetection(),
    {
    provide: HTTP_INTERCEPTORS,
    useClass: AuthInterceptor,
    multi: true
    }
  ],
  bootstrap: [AppComponent]
})
export class AppModule { }
