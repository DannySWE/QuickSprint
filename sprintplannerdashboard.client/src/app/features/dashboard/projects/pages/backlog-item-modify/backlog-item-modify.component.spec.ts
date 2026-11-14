import { ComponentFixture, TestBed } from '@angular/core/testing';
import { BacklogItemModifyComponent } from './backlog-item-modify.component';

describe('BacklogItemModifyComponent', () => {
  let component: BacklogItemModifyComponent;
  let fixture: ComponentFixture<BacklogItemModifyComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [BacklogItemModifyComponent],
    }).compileComponents();

    fixture = TestBed.createComponent(BacklogItemModifyComponent);
    component = fixture.componentInstance;
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
