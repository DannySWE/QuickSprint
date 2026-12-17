import { Component, computed, inject } from '@angular/core';
import { ProjectService } from '../projects/services/project.service';
import { HttpErrorResponse } from '@angular/common/http';
import { ProblemDetails } from './models/problem-details';

@Component({
  selector: 'quicksprint-error',
  standalone: true,
  styleUrl: './error.component.css',
  templateUrl: './error.component.html',
})
export class ErrorComponent {
  projectService = inject(ProjectService);
  projectResource = this.projectService.projectsResource;
  problem = computed<ProblemDetails | null>(() => {
  const httpErr = this.projectResource.error();

  // Check that it's an HttpErrorResponse AND check the nested .error body
  if (httpErr instanceof HttpErrorResponse && httpErr.error && typeof httpErr.error === 'object') {
    return httpErr.error as ProblemDetails;
  }

  return null;
});

}
