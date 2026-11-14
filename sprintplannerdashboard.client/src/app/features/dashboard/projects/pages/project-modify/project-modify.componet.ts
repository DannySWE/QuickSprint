import { Component, inject, input, OnInit, signal } from '@angular/core';
import { Router, RouterLink } from '@angular/router';
import { UpdateProjectModel } from '../../models/update-project-model';
import { ProjectService } from '../../services/project.service';
import { form, required, FormField } from '@angular/forms/signals';
import { ProjectModel } from '../../models/project-model';

@Component({
  selector: 'quicksprint-project-modify',
  standalone: true,
  styleUrl: './project-modify.componet.css',
  templateUrl: './project-modify.componet.html',
  imports: [FormField],
})
export class ProjectModifyComponet implements OnInit {

  projectService = inject(ProjectService);
  router = inject(Router);
  projectPublicId = input.required<string>();
  selectedProject = this.projectService.selectedProjectResource;
  updateProjectFormModel = signal<UpdateProjectModel>({name: ''});
  updateProjectForm = form(this.updateProjectFormModel, (schemaPath) => {
    required(schemaPath.name, {message: 'Project name is required.'});
  });


  ngOnInit(): void {
    if(!this.selectedProject.value())
      this.projectService.selectedProjectPublicId.set(this.projectPublicId());
  }
  onSubmit(event: Event)
  {
    event.preventDefault();
    if(!this.updateProjectFormModel().name)
    {
      console.log('Error');
      console.log(this.updateProjectFormModel());
      return;
    }
    
    console.log(this.updateProjectFormModel());
    this.projectService.patchProject(this.updateProjectFormModel())?.subscribe({
      next: res => {
        console.log('project update successful');
        this.projectService.selectedProjectResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.selectedProject.value()?.publicId}`);
      },
      error: err => {
        console.log(err);
      }
    });
  }
}
