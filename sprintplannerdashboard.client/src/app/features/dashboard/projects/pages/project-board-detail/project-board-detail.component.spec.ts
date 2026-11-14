import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectBoardDetailComponent } from './project-board-detail.component';

describe('ProjectBoardDetailComponent', () => {
  let component: ProjectBoardDetailComponent;
  let fixture: ComponentFixture<ProjectBoardDetailComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ProjectBoardDetailComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectBoardDetailComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
