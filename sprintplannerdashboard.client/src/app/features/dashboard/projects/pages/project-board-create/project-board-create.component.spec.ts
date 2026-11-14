import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectBoardCreateComponent } from './project-board-create.component';

describe('ProjectBoardCreateComponent', () => {
  let component: ProjectBoardCreateComponent;
  let fixture: ComponentFixture<ProjectBoardCreateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ProjectBoardCreateComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectBoardCreateComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
