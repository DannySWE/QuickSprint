import { Component, inject, signal } from '@angular/core';
import { form, required, FormField } from '@angular/forms/signals';
import { CreateProjectModel } from '../../models/create-project-model';
import { ProjectService } from '../../services/project.service';
import { AuthService } from '../../../../../core/auth/auth.service';
import { Router } from '@angular/router';

@Component({
  selector: 'quicksprint-project-create',
  standalone: true,
  styleUrl: './project-create.component.css',
  templateUrl: './project-create.component.html',
  imports: [FormField],
})
export class ProjectCreateComponent {

  // Services
  projectService = inject(ProjectService);
  authService = inject(AuthService);
  router = inject(Router);
  createProjectModel = signal<CreateProjectModel>({
    name: '',
    projectOwnerId: ''
  });

  createProjectForm = form(this.createProjectModel, (schemaPath) => {
      required(schemaPath.name, {message: 'Project name is required.'});
  });

  onSubmit(event: Event)
  {
    event.preventDefault();
    if(this.createProjectForm.name().invalid())
    {
      console.log(this.createProjectForm.name().errors().map(e => e.message));
      return;
    }
    this.createProjectModel.update(m => ({...m, projectOwnerId: this.authService.getClaims().UserID}));
    console.log(this.createProjectModel());
    this.projectService.createProject(this.createProjectForm().value()).subscribe({
      next: res => {
        console.log(res)
      this.router.navigateByUrl('/dashboard/projects').then(() => this.projectService.projectsResource.reload());

      },
      error: err => {
        console.error(err)
      }
    })
    
  }
}
