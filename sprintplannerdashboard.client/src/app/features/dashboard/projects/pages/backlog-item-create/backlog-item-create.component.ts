import { Component, inject, input, signal } from '@angular/core';
import { form, FormField, min, required } from '@angular/forms/signals';
import { ProjectService } from '../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CreateBacklogItemModel } from '../../models/create-backlog-item-model';

@Component({
  selector: 'quicksprint-backlog-item-create',
  standalone: true,
  styleUrl: './backlog-item-create.component.css',
  templateUrl: './backlog-item-create.component.html',
  imports: [FormField]
})
export class BacklogItemCreateComponent {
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
  createBacklogItemFormModel = signal<CreateBacklogItemModel>({
    title: '',
    description: '',
    status: '',
    storyPoints: 0,
    });

  createBacklogItemForm = form(this.createBacklogItemFormModel, (schemaPath) => {
    required(schemaPath.title, {message: 'Backlog item title is required.'});
    required(schemaPath.description, {message: 'Backlog item description is required.'});
    required(schemaPath.status, {message: 'Backlog item status is required.'});
    required(schemaPath.storyPoints, {message: 'Backlog item story points is required.'});
    min(schemaPath.storyPoints, 1, {message: 'Minimum story point is 1'});
  });


  ngOnInit(): void {
    if(!this.selectedProject.value())
      this.projectService.selectedProjectPublicId.set(this.projectPublicId());
    if(!this.selectedProjectBoard.value())
      this.projectService.selectedProjectBoardPublicId.set(this.projectBoardPublicId());
    if(!this.selectedSprint.value())
      this.projectService.selectedSprintPublicId.set(this.sprintPublicId());
    if(!this.selectedBacklogItem.value())
      this.projectService.selectedBacklogItemPublicId.set(this.backlogItemPublicId());
  }
  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.createBacklogItemForm())
    {
      console.log('Error');
      console.log(this.createBacklogItemForm());
      return;
    }

    this.projectService.createBacklogItem(this.createBacklogItemFormModel()).subscribe({
      next: res => {
        console.log('backlog item created');
        this.projectService.selectedSprintResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    })

  }
}
