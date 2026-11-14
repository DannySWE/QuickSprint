import { Component, computed, effect, inject, input, OnInit, Signal, signal } from '@angular/core';
import { ProjectCardComponent } from '../../components/project-card/project-card.component';
import { ProjectModel } from '../../models/project-model';
import { ProjectService } from '../../services/project.service';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'quicksprint-project-list',
  standalone: true,
  imports:[ProjectCardComponent, RouterLink],
  styleUrl: './project-list.component.css',
  templateUrl: './project-list.component.html',
})
export class ProjectListComponent implements OnInit{

  projectService = inject(ProjectService);
  projectResource = this.projectService.projectsResource;
  projects = computed(() => this.projectResource.value() ?? []);
  projectPublicId = input<string>('');

  ngOnInit(): void {
    console.log(this.projects());
  }

 

}
