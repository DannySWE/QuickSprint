import { Component, inject, input, Input, OnInit, signal } from '@angular/core';
import { ProjectModel } from '../../models/project-model';
import { ProjectService } from '../../services/project.service';
import { ProjectBoardModel } from '../../models/project-board-model';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'quicksprint-project-detail',
  standalone: true,
  imports: [RouterLink],
  styleUrl: './project-detail.component.css',
  templateUrl: './project-detail.component.html',
})
export class ProjectDetailComponent implements OnInit{
  projectService = inject(ProjectService);
  router = inject(Router);
  projectPublicId = input.required<string>();
  selectedProjectResource = this.projectService.selectedProjectResource;

  ngOnInit(): void {
    this.projectService.selectedProjectPublicId.set(this.projectPublicId());
    console.log(this.projectPublicId());
  }

  deleteProject(){
    const userChoice: boolean = confirm("Are you sure you want to delete this project?");
    if (userChoice) {
    // User clicked 'OK' (Yes)
    console.log("User chose: Yes");
    this.projectService.deleteProject()?.subscribe({
      next: res => {
        console.log('project deleted');
        this.router.navigateByUrl('/dashboard/projects');
        this.projectService.projectsResource.reload();
      }
    });
  } else {
    // User clicked 'Cancel' (No) or closed the dialog
    console.log("User chose: No");
    return;
    }
  }

  modifyProject(){
    this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/modify`);
  }

  createBoard(){
    this.router.navigateByUrl(`/dashboard/projects/projectboards/create`);
  }
}
