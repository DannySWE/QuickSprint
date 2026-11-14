import { ComponentFixture, TestBed } from '@angular/core/testing';
import { SprintCreateComponent } from './sprint-create.component';

describe('SprintCreateComponent', () => {
  let component: SprintCreateComponent;
  let fixture: ComponentFixture<SprintCreateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [SprintCreateComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(SprintCreateComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
