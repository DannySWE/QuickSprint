import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BacklogItemCreateComponent } from './backlog-item-create.component';

describe('BacklogItemCreateComponent', () => {
  let component: BacklogItemCreateComponent;
  let fixture: ComponentFixture<BacklogItemCreateComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [BacklogItemCreateComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(BacklogItemCreateComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
