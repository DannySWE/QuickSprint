import { Component, computed, effect, inject, input, OnInit, signal } from '@angular/core';
import { ProjectBoardModel } from '../../models/project-board-model';
import { SprintModel } from '../../models/sprint-model';
import { DatePipe, DecimalPipe, NgClass } from '@angular/common';
import { ProjectService } from '../../services/project.service';
import { single } from 'rxjs';
import { TaskModel } from '../../models/task-model';
import { BacklogItemModel } from '../../models/backlog-item-model';
import { AppRoutingModule } from '../../../../../app-routing-module';
import { Router, RouterLink } from '@angular/router';

@Component({
  selector: 'quicksprint-project-board-detail',
  standalone: true,
  imports: [DatePipe, DecimalPipe,RouterLink, NgClass],
  styleUrl: './project-board-detail.component.css',
  templateUrl: './project-board-detail.component.html',
})
export class ProjectBoardDetailComponent implements OnInit{
  // services
  projectService = inject(ProjectService);
  router = inject(Router);
  // variables to display
  selectedSprintBacklogItems = computed(() => this.selectedSprintResource.value()!.backlogItems.filter(bi => bi.sprintId === this.selectedSprintResource.value()?.id));
  selectedTask = signal<TaskModel | null>(null);
  selectedBacklogItemResource = this.projectService.selectedBacklogItemResource;
  selectedProjectBoardResource = this.projectService.selectedProjectBoardResource;
  selectedSprintResource = this.projectService.selectedSprintResource;
  //input signal
  projectBoardPublicId = input.required<string>();
  projectPublicId = input.required<string>();
  // backlog item and sprint array indexes
  selectedSprintIndex: number | null = null;
  selectedBacklogItemIndex: number | null = null;
  selectedNotActiveTaskIndex: number | null = null;
  selectedInProgressTaskIndex: number | null = null;
  selectedCompletedTaskIndex: number | null = null;

ngOnInit(): void {
  this.projectService.selectedProjectBoardPublicId.set(this.projectBoardPublicId());
  this.projectService.selectedSprintPublicId.set(null);

}


  selectSprintClick(sprint: SprintModel, index: number)
  {
    this.projectService.selectedSprintPublicId.set(sprint.publicId);
    this.selectedSprintIndex = index;
    console.log(sprint);
  }

  selectBacklogItemClick(backlogItem: BacklogItemModel, index: number){
    console.log('backlogitem selected');
    if(!backlogItem)
      return undefined;

    this.selectedBacklogItemIndex = index;
    this.selectedNotActiveTaskIndex = null;
    this.selectedInProgressTaskIndex = null;
    this.selectedCompletedTaskIndex = null;
  
  }

  selectedProjectBoard(id: string)
  {
    this.projectService.selectedProjectBoardPublicId.set(id);
  }

  onDeleteProjectBoardClick(){
    const userChoice: boolean = confirm("Are you sure you want to delete this project board?");
    if (userChoice) {
    // User clicked 'OK' (Yes)
    console.log("User chose: Yes");
    this.projectService.deleteProjectBoard()?.subscribe({
      next: res => {
        console.log('project deleted');
        this.projectService.selectedProjectResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectService.selectedProjectPublicId()}`);
      }
    });
  } else {
    // User clicked 'Cancel' (No) or closed the dialog
    console.log("User chose: No");
    return;
    }

  }
  onModifyProjectBoardClick(){
    this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}/modify`);
  }
  createSprint(){
    this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}/sprint/create`);
  }
  openModifySprint(){
    this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}/sprint/${this.projectService.selectedSprintPublicId()}/modify`);
  }

  onDeleteSprintClick(){
    if(this.selectedSprintIndex == null)
    {
      alert('No sprint selected.');
      return;
    }
    const userChoice: boolean = confirm(`Are you sure you want to delete sprint: ${this.selectedSprintResource.value()?.name}?`);
    if (userChoice) {
    // User clicked 'OK' (Yes)
    console.log("User chose: Yes");
    this.projectService.deleteSprint()?.subscribe({
      next: res => {
        console.log('sprint deleted');
        // this.router.navigateByUrl('/dashboard/projects');
        this.projectService.selectedProjectBoardResource.reload();
      }
    });
  } else {
    // User clicked 'Cancel' (No) or closed the dialog
    console.log("User chose: No");
    return;
    }
  }

  onCreateBacklogItemClick(){
    this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectPublicId()}/projectboard/${this.projectBoardPublicId()}/sprint/${this.selectedSprintResource.value()?.publicId}/backlogitem/create`);
  }


}
