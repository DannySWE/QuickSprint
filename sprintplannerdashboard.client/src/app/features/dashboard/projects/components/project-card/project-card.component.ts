import { Component, input } from '@angular/core';
import { required } from '@angular/forms/signals';
import { ProjectModel } from '../../models/project-model';

@Component({
  selector: 'quicksprint-project-card',
  standalone: true,
  styleUrl: './project-card.component.css',
  templateUrl: './project-card.component.html',
})
export class ProjectCardComponent {

  project = input<ProjectModel>();
}
