import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectBoardModifyComponent } from './project-board-modify.component';

describe('ProjectBoardModifyComponent', () => {
  let component: ProjectBoardModifyComponent;
  let fixture: ComponentFixture<ProjectBoardModifyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ProjectBoardModifyComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectBoardModifyComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
