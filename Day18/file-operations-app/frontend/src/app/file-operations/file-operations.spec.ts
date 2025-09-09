import { ComponentFixture, TestBed } from '@angular/core/testing';
import {FileOperations } from './file-operations';


describe('FileOperations', () => {
  let component: FileOperations;
  let fixture: ComponentFixture<FileOperations>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [FileOperations]
    })
    .compileComponents();

    fixture = TestBed.createComponent(FileOperations);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
