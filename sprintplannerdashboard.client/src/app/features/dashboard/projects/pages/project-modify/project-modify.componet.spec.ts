import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ProjectModifyComponet } from './project-modify.componet';

describe('ProjectModifyComponet', () => {
  let component: ProjectModifyComponet;
  let fixture: ComponentFixture<ProjectModifyComponet>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ProjectModifyComponet],
    }).compileComponents();

    fixture = TestBed.createComponent(ProjectModifyComponet);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
