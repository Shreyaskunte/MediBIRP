import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Login } from './auth/login/login';
import { Register } from './auth/register/register';
import { NoteCreate } from './notes/note-create/note-create';
//import { NoteDetail } from './notes/note-detail/note-detail';
import { AuthGuard } from './auth/auth-guard';
import { AuthInterceptor } from './auth/auth-interceptor';
import { NotesList } from './notes/notes-list/notes-list';
import { Home } from './home/home';
import { Dashboard } from './dashboard/dashboard';
import { NoteDetail } from './notes/note-detail/note-detail';

const routes: Routes = [
  { path: '', component: Home },
  { path: 'login', component: Login },
  { path: 'register', component: Register},
  { path: 'dashboard', component: Dashboard, canActivate: [AuthGuard] },
  { path: 'notes', component: NotesList, canActivate: [AuthGuard]},
  { path: 'notes/create', component: NoteCreate, canActivate: [AuthGuard] },
  { path: 'notes/:id', component: NoteDetail },
  { path: '**', redirectTo: '' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
