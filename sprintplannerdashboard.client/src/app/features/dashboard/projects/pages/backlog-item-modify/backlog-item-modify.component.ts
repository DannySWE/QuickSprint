import { Component, effect, inject, input, signal } from '@angular/core';
import { form, FormField, min, required } from '@angular/forms/signals';
import { ProjectService } from '../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';
import { UpdateBacklogItemModel } from '../../models/update-backlog-item-model';

@Component({
  selector: 'quicksprint-backlog-item-modify',
  standalone: true,
  styleUrl: './backlog-item-modify.component.css',
  templateUrl: './backlog-item-modify.component.html',
  imports: [FormField]
})
export class BacklogItemModifyComponent {
  projectService = inject(ProjectService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  projectPublicId = input.required<string>();
  projectBoardPublicId = input.required<string>();
  sprintPublicId = input.required<string>();
  backlogItemPublicId = input.required<string>();
  selectedProject = this.projectService.selectedProjectResource;
  selectedProjectBoard = this.projectService.selectedProjectBoardResource;
  selectedSprint = this.projectService.selectedSprintResource;
  selectedBacklogItem = this.projectService.selectedBacklogItemResource;
  modifyBacklogItemFormModel = signal<UpdateBacklogItemModel>({
    title: '',
    description: '',
    status: '',
    storyPoints: 0,
    });

  modifyBacklogItemForm = form(this.modifyBacklogItemFormModel, (schemaPath) => {
    required(schemaPath.title, {message: 'Backlog item title is required.'});
    required(schemaPath.description, {message: 'Backlog item description is required.'});
    required(schemaPath.status, {message: 'Backlog item status is required.'});
    required(schemaPath.storyPoints, {message: 'Backlog item story points is required.'});
    min(schemaPath.storyPoints, 1, {message: 'Minimum story point is 1'});
  });

  constructor() {
    // 1. Sync route inputs to ProjectService whenever they change
    effect(() => {
    const boardId = this.projectBoardPublicId();
    const sprintId = this.sprintPublicId();
    const backlogId = this.backlogItemPublicId();

    this.projectService.selectedProjectBoardPublicId.set(boardId);
    this.projectService.selectedSprintPublicId.set(sprintId);
    this.projectService.selectedBacklogItemPublicId.set(backlogId);

    // Clear previous sprint values immediately when ID changes
    this.modifyBacklogItemFormModel.set({
      title: '',
      description: '',
      status: '',
      storyPoints: 0,
    });
  });

    // 2. Populate form automatically once selectedSprintResource finishes loading
    effect(() => {
    if (!this.selectedBacklogItem.isLoading() && this.selectedBacklogItem.hasValue()) {
      const backlogItem = this.selectedBacklogItem.value();

      this.modifyBacklogItemFormModel.set({
        title: backlogItem.title ?? '',
        description: backlogItem.description ?? '',
        status: backlogItem.status ?? '',
        storyPoints: backlogItem.storyPoints ?? 0,
      });
    }
  })
};

  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.modifyBacklogItemForm())
    {
      console.log('Error');
      console.log(this.modifyBacklogItemForm());
      return;
    }

    this.projectService.patchBacklogItem(this.modifyBacklogItemFormModel())?.subscribe({
      next: res => {
        console.log('backlog item created');
        this.projectService.selectedBacklogItemResource.reload();
        this.router.navigateByUrl(`/dashboard/backlogitem/${this.backlogItemPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    });

  }
}
