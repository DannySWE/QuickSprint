import { Component, computed, effect, inject, input, OnInit, Signal, signal } from '@angular/core';
import { ProjectCardComponent } from '../../components/project-card/project-card.component';
import { ProjectModel } from '../../models/project-model';
import { ProjectService } from '../../services/project.service';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'quicksprint-project-list',
  standalone: true,
  imports:[ProjectCardComponent, RouterLink],
  styleUrl: './project-list.component.css',
  templateUrl: './project-list.component.html',
})
export class ProjectListComponent implements OnInit{

  projectService = inject(ProjectService);
  router = inject(Router);
  projectResource = this.projectService.projectsResource;
  projects = computed(() => this.projectResource.value() ?? []);
  projectPublicId = input<string>('');
  constructor()
  {
    const projectResourceEffect = effect(() => {
      if(this.projectResource.error())
      {
        this.router.navigateByUrl('/dashboard/error');
      }
    });
  }

  ngOnInit(): void {
    if(this.projectResource.hasValue())
      console.log(this.projects());
    else{
      
    }
  }

 

}
