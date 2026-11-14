import { Component, inject, signal } from '@angular/core';
import { ProjectService } from '../../services/project.service';
import { CreateProjectBoardModel } from '../../models/create-project-board-model';
import { form, FormField, required } from '@angular/forms/signals';
import { Router } from '@angular/router';

@Component({
  selector: 'quicksprint-project-board-create',
  standalone: true,
  styleUrl: './project-board-create.component.css',
  templateUrl: './project-board-create.component.html',
  imports: [FormField]
})
export class ProjectBoardCreateComponent {

  projectService = inject(ProjectService);
  router = inject(Router);
  projectBoardFormModel = signal<CreateProjectBoardModel>({name: ''});

  projectBoardForm = form(this.projectBoardFormModel, (schemaPath) => {
    required(schemaPath.name, {message: 'Project board name is required.'});
  });

  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.projectBoardFormModel().name)
    {
      console.log('Error');
      console.log(this.projectBoardFormModel());
      return;
    }

    this.projectService.createProjectBoard(this.projectBoardFormModel())?.subscribe({
      next: res => {
        console.log('project board created successful');
        this.projectService.selectedProjectResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectService.selectedProjectPublicId()}`);
      },
      error: err => {
        console.log(err);
      }
    });
    
    console.log(this.projectBoardFormModel());
  }

}
