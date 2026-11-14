import { Component, inject, input, signal } from '@angular/core';
import { form, FormField, required } from '@angular/forms/signals';
import { ProjectService } from '../../services/project.service';
import { ActivatedRoute, Router } from '@angular/router';
import { CreateSprintModel } from '../../models/create-sprint-model';

@Component({
  selector: 'quicksprint-sprint-create',
  standalone: true,
  styleUrl: './sprint-create.component.css',
  templateUrl: './sprint-create.component.html',
  imports: [FormField]
})
export class SprintCreateComponent {
  projectService = inject(ProjectService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  projectPublicId = input.required<string>();
  projectBoardPublicId = input.required<string>();
  selectedProject = this.projectService.selectedProjectResource;
  createSprintFormModel = signal<CreateSprintModel>({
    name: '',
    goal: '',
    status: '',
    startDate: new Date(),
    endDate: new Date(),
    });

  createSprintForm = form(this.createSprintFormModel, (schemaPath) => {
    required(schemaPath.name, {message: 'Sprint name is required.'});
    required(schemaPath.goal, {message: 'Sprint goal is required.'});
    required(schemaPath.status, {message: 'Sprint status is required.'});
    required(schemaPath.startDate, {message: 'Sprint start date is required.'});
    required(schemaPath.endDate, {message: 'Sprint end date is required.'});
  });


  ngOnInit(): void {
    if(!this.selectedProject.value())
      this.projectService.selectedProjectPublicId.set(this.projectPublicId());
  }
  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.createSprintFormModel().name)
    {
      console.log('Error');
      console.log(this.createSprintFormModel());
      return;
    }

    this.projectService.createSprint(this.createSprintFormModel()).subscribe({
      next: res => {
        console.log('sprint created');
        this.projectService.selectedProjectBoardResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    })
  }
}
