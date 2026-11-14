import { Component, effect, inject, input, signal } from '@angular/core';
import { ProjectService } from '../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';
import { UpdateSprintModel } from '../../models/update-sprint-model';
import { form, FormField, required } from '@angular/forms/signals';

@Component({
  selector: 'quicksprint-sprint-modify',
  standalone: true,
  styleUrl: './sprint-modify.component.css',
  templateUrl: './sprint-modify.component.html',
  imports: [FormField]
})
export class SprintModifyComponent {
 projectService = inject(ProjectService);
  router = inject(Router);
  route = inject(ActivatedRoute);

  projectPublicId = input.required<string>();
  projectBoardPublicId = input.required<string>();
  sprintPublicId = input.required<string>();

  selectedProjectBoard = this.projectService.selectedProjectBoardResource;
  selectedSprint = this.projectService.selectedSprintResource;

  updateSprintFormModel = signal<UpdateSprintModel>({
    name: '',
    goal: '',
    status: '',
    startDate: new Date(), // Use 'YYYY-MM-DD' string if bound to <input type="date">
    endDate: new Date(),
  });

  modifySprintForm = form(this.updateSprintFormModel, (schemaPath) => {
    required(schemaPath.name, { message: 'Sprint name is required.' });
    required(schemaPath.goal, { message: 'Sprint goal is required.' });
    required(schemaPath.status, { message: 'Sprint status is required.' });
    required(schemaPath.startDate, { message: 'Sprint start date is required.' });
    required(schemaPath.endDate, { message: 'Sprint end date is required.' });
  });

  constructor() {
    // 1. Sync route inputs to ProjectService whenever they change
    effect(() => {
    const boardId = this.projectBoardPublicId();
    const sprintId = this.sprintPublicId();

    this.projectService.selectedProjectBoardPublicId.set(boardId);
    this.projectService.selectedSprintPublicId.set(sprintId);

    // Clear previous sprint values immediately when ID changes
    this.updateSprintFormModel.set({
      name: '',
      goal: '',
      status: '',
      startDate: new Date(),
      endDate: new Date(),
    });
  });

    // 2. Populate form automatically once selectedSprintResource finishes loading
    effect(() => {
    if (!this.selectedSprint.isLoading() && this.selectedSprint.hasValue()) {
      const sprint = this.selectedSprint.value();

      this.updateSprintFormModel.set({
        name: sprint.name ?? '',
        goal: sprint.goal ?? '',
        status: sprint.status ?? '',
        startDate: new Date(this.toInputDate(sprint.startDate)),
        endDate: new Date(this.toInputDate(sprint.endDate)),
      });
    }
  });
}

  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.updateSprintFormModel().name)
    {
      console.log('Error');
      console.log(this.updateSprintFormModel());
      return;
    }

    this.projectService.patchSprint(this.updateSprintFormModel())?.subscribe({
      next: res => {
        console.log('sprint updated');
        this.projectService.selectedProjectBoardResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    });
  }


  private toInputDate(isoDate?: string | Date | null): string {
  if (!isoDate) return '';

  const str = typeof isoDate === 'string' ? isoDate : isoDate.toISOString();

  // Catch .NET DateTime.MinValue ("0001-01-01T00:00:00")
  return str;

  }
}
