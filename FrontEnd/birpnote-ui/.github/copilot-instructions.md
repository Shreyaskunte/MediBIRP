# Copilot / AI agent instructions — birpnote-ui

Short, actionable guidance to help an AI agent make productive edits in this repo.

## Quick facts
- Angular 20 app (generated with Angular CLI). See `README.md` for basic CLI commands.
- Dev server: `npm start` (runs `ng serve`) → app at http://localhost:4200
- Tests: `npm test` (Karma). Build: `npm run build`.
- UI uses Bootstrap + @ng-bootstrap/ng-bootstrap (modals are used per-feature).

## Important local integrations (must run during development)
- The frontend calls two backend APIs directly (no dev proxy configured):
  - Users: `https://localhost:7285/api/users` (see `src/app/auth/auth.ts`)
  - Notes: `https://localhost:7161/api/notes` (see `src/app/notes/notes.service.ts`)
- If API calls fail during local dev, ensure the backends are running on these ports or edit the base URL in the files above.
- Note: there is no `proxy.conf.json` in this repo; cross-origin/CORS is handled by the backend.

## Auth & HTTP
- Auth storage: JWT saved in `localStorage` under key `jwt`; user email under `userEmail` (see `src/app/auth/auth.ts`).
- AuthGuard uses `Auth.getToken()` to gate routes (see `src/app/auth/auth-guard.ts`).
- AuthInterceptor attaches `Authorization: Bearer <token>` to outgoing HTTP requests (registered in `AppModule` via `HTTP_INTERCEPTORS`).

## UI patterns & examples (use these as templates)
- Feature folders: `src/app/<feature>/...` (component files follow `.ts`, `.html`, `.css`, `.spec.ts`).
- Modal components: pattern is `const modalRef = this.modalService.open(Component, opts); modalRef.componentInstance.<prop> = ...; modalRef.result.then(...).catch(() => {});`.
  - Example: Edit/Delete modals in `src/app/notes/note-detail/note-detail.ts` using `NoteEdit` and `NoteDelete`.
- Single source of truth: load/update data via services (e.g., `NotesService`) and re-fetch on modal result or after mutation.

## Services & data flow
- `NotesService` provides: `getNotes()`, `getNoteById(id)`, `createNote()`, `update(id, data)`, `delete(id)` (see `src/app/notes/notes.service.ts`).
- Components call service methods and subscribe to Observables to drive UI updates.
- Models live alongside features (e.g., `src/app/notes/note.model.ts`).

## App-level considerations
- AppModule includes `provideZonelessChangeDetection()` and `provideBrowserGlobalErrorListeners()` — be careful when changing change detection or global error behavior; tests may assume these providers are present.
- Modal components are declared in `AppModule` (e.g., `NoteEdit`, `NoteDelete`) so they can be used by `NgbModal`.

## Tests & conventions
- Unit tests use Karma/Jasmine; create components with `TestBed.createComponent` like other Angular projects (see `*.spec.ts` files under features).
- Prettier is configured via `package.json` (printWidth and Angular HTML parser option) — follow it for formatting.

## Small gotchas discovered
- `NotesService` imports `NoteEdit` and `NoteDelete` but does not use them; this looks like leftover imports and can be cleaned.
- Route protections: `notes` routes use `AuthGuard`, but `notes/:id` route is **not** protected — double-check if this is intentional.

## Suggested tasks an AI agent can do first
- Add a `proxy.conf.json` or environment-based API baseUrl if the developer wants to avoid running backends on specific ports.
- Remove unused imports in `src/app/notes/notes.service.ts` (NoteEdit/NoteDelete).
- Add a short CONTRIBUTING or developer quickstart note documenting that backend APIs must run on ports 7161/7285 or that base URLs can be changed.

---
If you want, I can open a draft PR with the above file added and/or refine any section (e.g., add exact VS Code launch config for debugging or a small script to toggle API base URLs). What should I improve or add? 
