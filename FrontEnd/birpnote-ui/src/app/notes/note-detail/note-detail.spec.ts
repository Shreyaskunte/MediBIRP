import { ComponentFixture, TestBed } from '@angular/core/testing';

import { NoteDetail } from './note-detail';

describe('NoteDetail', () => {
  let component: NoteDetail;
  let fixture: ComponentFixture<NoteDetail>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [NoteDetail]
    })
    .compileComponents();

    fixture = TestBed.createComponent(NoteDetail);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
