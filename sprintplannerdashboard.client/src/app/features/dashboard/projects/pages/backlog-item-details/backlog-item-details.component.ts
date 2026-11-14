import { Component, inject, input, OnInit } from '@angular/core';
import { BacklogItemCardComponent } from './components/backlog-item-card/backlog-item-card.component';
import { SideNavComponent } from '../../../../../shared/features/side-nav/side-nav.component';
import { ProjectService } from '../../services/project.service';
import { DatePipe } from '@angular/common';
import { Router } from '@angular/router';

@Component({
  selector: 'quicksprint-backlog-item-details',
  standalone: true,
  imports: [BacklogItemCardComponent, DatePipe],
  styleUrl: './backlog-item-details.component.css',
  templateUrl: './backlog-item-details.component.html',
})
export class BacklogItemDetailsComponent implements OnInit {
  projectService = inject(ProjectService);
  router = inject(Router);
  backlogItemPublicId = input.required<string>();

  ngOnInit(): void {
    this.projectService.selectedBacklogItemPublicId.set(null);
    this.projectService.selectedBacklogItemPublicId.set(this.backlogItemPublicId());
  }

   handleDeleteBacklogItem(): void {
    if(!this.backlogItemPublicId())
    {
      console.log("no backlog item found")
      return;
    }

      const userChoice: boolean = confirm("Are you sure you want to delete this backlog item?");
    if (userChoice) {
    // User clicked 'OK' (Yes)
    console.log("User chose: Yes");
    this.projectService.deleteBacklogItem()?.subscribe({
      next: res => {
        console.log('backlog item deleted');
        this.projectService.selectedProjectBoardResource.reload();
        this.router.navigateByUrl(`/dashboard/projects/detail/${this.projectService.selectedProjectPublicId()}/projectboard/${this.projectService.selectedProjectBoardPublicId()}`);
      }
    });
  } else {
    // User clicked 'Cancel' (No) or closed the dialog
    console.log("User chose: No");
    return;
    }
  }

  handleModifyBacklogItem(): void {
    this.router.navigateByUrl(`/dashboard/backlogitem/${this.backlogItemPublicId()}/modify`);
  }

  handleCreateTaskBtnClick()
  {
    if(!this.projectService.selectedBacklogItemResource.value())
    {
      console.log('backlog item resource is null');
      return;
    }

    this.router.navigateByUrl(`/dashboard/backlogitem/${this.backlogItemPublicId()}/task/create`);
    
  }
  handleModifyTaskBtnClick()
  {
    this.router.navigateByUrl(`/dashboard/backlogitem/${this.backlogItemPublicId()}/task/${this.projectService.selectedTaskId()}/modify`);
  }
  handleDeleteTaskBtnClick()
  {
    const userChoice: boolean = confirm("Are you sure you want to delete this task?");
    if (userChoice) {
    // User clicked 'OK' (Yes)
    console.log("User chose: Yes");
    this.projectService.deleteTask()?.subscribe({
      next: res => {
        console.log('task item deleted');
        this.projectService.selectedBacklogItemResource.reload();
      }
    });
  } else {
    // User clicked 'Cancel' (No) or closed the dialog
    console.log("User chose: No");
    return;
    }
  }
}
