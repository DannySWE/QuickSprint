import { Component, effect, inject, input, OnInit, signal } from '@angular/core';
import { form, FormField, min, required } from '@angular/forms/signals';
import { ProjectService } from '../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';
import { UpdateTaskModel } from '../../models/update-task-model';

@Component({
  selector: 'quicksprint-task-modify',
  standalone: true,
  styleUrl: './task-modify.component.css',
  templateUrl: './task-modify.component.html',
  imports: [FormField]
})
export class TaskModifyComponent{
  
  projectService = inject(ProjectService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  taskId = input.required<string>();
  projectPublicId = input.required<string>();
  projectBoardPublicId = input.required<string>();
  sprintPublicId = input.required<string>();
  backlogItemPublicId = input.required<string>();
  selectedProject = this.projectService.selectedProjectResource;
  selectedProjectBoard = this.projectService.selectedProjectBoardResource;
  selectedSprint = this.projectService.selectedSprintResource;
  selectedBacklogItem = this.projectService.selectedBacklogItemResource;
  updateTaskFormModel = signal<UpdateTaskModel>({
    title: '',
    inProgress: false,
    complete: false,
    estimatedHoursForCompletion: 0,
    });

  updateTaskForm = form(this.updateTaskFormModel, (schemaPath) => {
    required(schemaPath.title, {message: 'Task title is required.'});
    required(schemaPath.estimatedHoursForCompletion, {message: 'Task ETA(in hours) is required.'});
    min(schemaPath.estimatedHoursForCompletion, 1, {message: 'Minimum ETA is 1'});
  });

  constructor(){
    effect(() => {
        this.projectService.selectedTaskId.set(this.taskId());
        this.projectService.selectedBacklogItemPublicId.set(this.backlogItemPublicId())
        const selectedTask = this.selectedBacklogItem.value()?.tasks.find(t => t.id === this.taskId());
        this.updateTaskFormModel.set({
          title: selectedTask?.title ?? '',
          inProgress: selectedTask?.inProgress ?? false,
          complete: selectedTask?.complete ?? false,
          estimatedHoursForCompletion: selectedTask?.estimatedHoursForCompletion ?? 0,
        });

    });
  }

  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.updateTaskForm())
    {
      console.log('Error');
      console.log(this.updateTaskForm());
      return;
    }

    this.projectService.patchTask(this.updateTaskFormModel()).subscribe({
      next: res => {
        console.log('task updated');
        this.projectService.selectedBacklogItemResource.reload();
        this.router.navigateByUrl(`/dashboard/backlogitem/${this.backlogItemPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    })

  }

}
