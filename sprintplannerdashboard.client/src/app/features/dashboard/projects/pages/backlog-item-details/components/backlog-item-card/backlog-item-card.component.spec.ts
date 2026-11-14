import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BacklogItemCardComponent } from './backlog-item-card.component';

describe('BacklogItemCardComponent', () => {
  let component: BacklogItemCardComponent;
  let fixture: ComponentFixture<BacklogItemCardComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [BacklogItemCardComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(BacklogItemCardComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
