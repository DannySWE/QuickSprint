import { Component, inject, input, signal } from '@angular/core';
import { ProjectService } from '../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CreateTaskModel } from '../../models/create-task-model';
import { form, FormField, min, required } from '@angular/forms/signals';

@Component({
  selector: 'quicksprint-task-create',
  standalone: true,
  styleUrl: './task-create.component.css',
  templateUrl: './task-create.component.html',
  imports: [FormField]
})
export class TaskCreateComponent {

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
  createTaskFormModel = signal<CreateTaskModel>({
    title: '',
    inProgress: false,
    complete: false,
    estimatedHoursForCompletion: 0,
    });

  createTaskForm = form(this.createTaskFormModel, (schemaPath) => {
    required(schemaPath.title, {message: 'Task title is required.'});
    required(schemaPath.estimatedHoursForCompletion, {message: 'Task ETA(in hours) is required.'});
    min(schemaPath.estimatedHoursForCompletion, 1, {message: 'Minimum ETA is 1'});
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
    if(!this.createTaskForm())
    {
      console.log('Error');
      console.log(this.createTaskForm());
      return;
    }

    this.projectService.createTask(this.createTaskFormModel()).subscribe({
      next: res => {
        console.log('task created');
        this.projectService.selectedBacklogItemResource.reload();
        this.router.navigateByUrl(`/dashboard/backlogitem/${this.backlogItemPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    })

  }
}
