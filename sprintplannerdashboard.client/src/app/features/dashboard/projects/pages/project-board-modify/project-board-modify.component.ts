import { Component, inject, input, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { ProjectService } from '../../services/project.service';
import { UpdateProjectBoardModel } from '../../models/update-project-board-model';
import { form, FormField, required } from '@angular/forms/signals';

@Component({
  selector: 'quicksprint-project-board-modify',
  standalone: true,
  styleUrl: './project-board-modify.component.css',
  templateUrl: './project-board-modify.component.html',
  imports: [FormField]
})
export class ProjectBoardModifyComponent {
  projectService = inject(ProjectService);
  router = inject(Router);
  route = inject(ActivatedRoute);
  projectBoardPublicId = input.required<string>();
  projectPublicId = input.required<string>();
  selectedProjectBoard = this.projectService.selectedProjectBoardResource;
  updateProjectBoardFormModel = signal<UpdateProjectBoardModel>({name: ''});
  updateProjectBoardForm = form(this.updateProjectBoardFormModel, (schemaPath) => {
    required(schemaPath.name, {message: 'Project board name is required.'});
  });


  ngOnInit(): void {
    console.log(this.projectPublicId());
    console.log(this.projectBoardPublicId());
    if(!this.selectedProjectBoard.value())
      this.projectService.selectedProjectBoardPublicId.set(this.projectBoardPublicId());
    if(!this.projectService.selectedProjectResource.value())
      this.projectService.selectedProjectPublicId.set(this.projectPublicId());
  }

  onSubmit(event: Event){
    event.preventDefault();

    if(!this.updateProjectBoardFormModel().name)
    {
      console.log('name required.');
      return;
    }

    this.projectService.patchProjectBoard(this.updateProjectBoardFormModel())?.subscribe({
      next: res => {
        console.log('updated project board successful.');
        this.projectService.selectedProjectBoardResource.reload();
        this.router.navigate(['..'], {relativeTo: this.route});
      }
    })
  }
}
