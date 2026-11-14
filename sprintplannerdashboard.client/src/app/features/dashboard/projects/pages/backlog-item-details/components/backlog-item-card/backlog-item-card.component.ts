import { Component, computed, effect, inject, input, OnInit, output, signal } from '@angular/core';
import { ProjectService } from '../../../../services/project.service';
import { DatePipe, DecimalPipe } from '@angular/common';
import { BacklogItemModel } from '../../../../models/backlog-item-model';
import { TaskModel } from '../../../../models/task-model';

@Component({
  selector: 'quicksprint-backlog-item-card',
  standalone: true,
  imports:[DatePipe, DecimalPipe],
  styleUrl: './backlog-item-card.component.css',
  templateUrl: './backlog-item-card.component.html',
})
export class BacklogItemCardComponent implements OnInit{
  // services
  projectService = inject(ProjectService);
  // variables to display
  selectedSprintBacklogItems = signal<BacklogItemModel[] | null>(null);
  selectedBacklogItemResource = this.projectService.selectedBacklogItemResource;
  selectedTask = signal<TaskModel | null>(null);
  //input signal
  backlogItemPublicId = input.required<string>();
  // backlog item and sprint array indexes
  selectedSprintIndex: number | null = null;
  selectedBacklogItemIndex: number | null = null;
  selectedNotActiveTaskIndex: number | null = null;
  selectedInProgressTaskIndex: number | null = null;
  selectedCompletedTaskIndex: number | null = null;
  // Output events
  deleteBacklogItemBtnClicked = output<void>();
  modifyBacklogItemBtnClicked = output<void>();
  createTaskBtnClicked = output<void>();
  modifyTaskBtnClicked = output<void>();
  deleteTaskBtnClicked = output<void>();

  constructor(){
    effect(() => {
      if(this.selectedBacklogItemResource.value())
        this.calculateProgress();
    });

    effect(() => {
      if(this.selectedTask())
        this.projectService.selectedTaskId.set(this.selectedTask()?.id ?? null);
    })
  }

  ngOnInit(): void {
    this.projectService.selectedBacklogItemPublicId.set(this.backlogItemPublicId());
  }

  selectedTaskClick(task: TaskModel, index: number)
  {
    if (task.complete === false && task.inProgress === false)
      {
        this.selectedNotActiveTaskIndex = index;
        this.selectedInProgressTaskIndex = null;
        this.selectedCompletedTaskIndex = null;
        this.selectedTask.set(task);
        console.log(task);
      }
    if (task.complete === false && task.inProgress === true)
      {
        this.selectedNotActiveTaskIndex = null;
        this.selectedInProgressTaskIndex = index;
        this.selectedCompletedTaskIndex = null;
        this.selectedTask.set(task);
      }
    if (task.complete === true && task.inProgress === false)
      {
        this.selectedNotActiveTaskIndex = null;
        this.selectedInProgressTaskIndex = null;
        this.selectedCompletedTaskIndex = index;
        this.selectedTask.set(task);
      }
  }

  getTasksForStatus(status: string): TaskModel[] | undefined
  {
    switch(status){
      case "not_active":
        return this.selectedBacklogItemResource.value()?.tasks.filter(t => t.complete === false && t.inProgress == false);
      case "in_progress":
        return this.selectedBacklogItemResource.value()?.tasks.filter(t => t.complete === false && t.inProgress == true);
      case "completed":
        return this.selectedBacklogItemResource.value()?.tasks.filter(t => t.complete === true && t.inProgress == false);
      default:
        console.log('No tasks found');
        return [];
    }
  }

  calculateProgress(){
    this.selectedBacklogItemResource.value.update(bi => {
      if (!bi) return bi;
      let totalTasks = bi?.tasks.length || 0;
      let completedTasks = bi?.tasks.filter(t => t.complete == true).length || 0;
      bi.completionPercentage = totalTasks > 0 ? Math.round((completedTasks / totalTasks) * 100)
      : 0;
      return bi;
    });
  }

  handleCommit(){
    if(!this.selectedTask())
    {
      alert('No task selected.');
      return;
    }
    if(this.selectedTask()?.inProgress === true)
    {
      alert('Selected task is already in progress');
      return;
    }
    if(this.selectedTask()?.complete === true)
    {
      alert('Selected task is already in complete');
      return;
    }

    console.log(this.selectedBacklogItemResource.value()?.tasks);
    console.log(this.selectedTask()?.id);
    this.selectedBacklogItemResource.update(bi => {
      const task = bi?.tasks.find(t => t.id === this.selectedTask()?.id);
      task!.inProgress = true;
      return bi;
    });
    this.selectedTask.set(null);
    this.selectedNotActiveTaskIndex = null;
    this.selectedInProgressTaskIndex = null;
    this.selectedCompletedTaskIndex = null;
  }

  handleFinish(){
     if(!this.selectedTask())
    {
      alert('No task selected.');
      return;
    }
    if(this.selectedTask()?.inProgress === false)
    {
      alert('Selected task is not commited');
      return;
    }
    if(this.selectedTask()?.complete === true)
    {
      alert('Selected task is already in complete');
      return;
    }
    console.log(this.selectedBacklogItemResource.value()?.tasks);
    console.log(this.selectedTask()?.id);
    this.selectedBacklogItemResource.value.update(bi => {
      const task = bi?.tasks.find(t => t.id === this.selectedTask()?.id);
      task!.inProgress = false;
      task!.complete = true;
      return bi;
    });
    this.selectedTask.set(null);
    this.selectedNotActiveTaskIndex = null;
    this.selectedInProgressTaskIndex = null;
    this.selectedCompletedTaskIndex = null;
    this.calculateProgress();
  }

  handleRevert()
  {
     if(!this.selectedTask())
    {
      alert('No task selected.');
      return;
    }
    if(this.selectedTask()?.inProgress != false)
    {
      alert('Selected task is commited or complete');
      return;
    }
    if(this.selectedTask()?.complete != true)
    {
      alert('Selected task is not complete');
      return;
    }
    console.log(this.selectedBacklogItemResource.value()?.tasks);
    console.log(this.selectedTask()?.id);
    this.selectedBacklogItemResource.update(bi => {
      const task = bi?.tasks.find(t => t.id === this.selectedTask()?.id);
      task!.inProgress = false;
      task!.complete = false;
      return bi;
    });
    this.selectedTask.set(null);
    this.selectedNotActiveTaskIndex = null;
    this.selectedInProgressTaskIndex = null;
    this.selectedCompletedTaskIndex = null;
    this.calculateProgress();
  }
// getters
  get isCommitBtnDisabled(): boolean
  {
    const inactiveTasks = this.getTasksForStatus('not_active');
    return !inactiveTasks || inactiveTasks.length === 0;
  }
  get isFinishBtnDisabled(): boolean
  {
    const inactiveTasks = this.getTasksForStatus('in_progress');
    return !inactiveTasks || inactiveTasks.length === 0;
  }
  get isRevertBtnDisabled(): boolean
  {
    const inactiveTasks = this.getTasksForStatus('completed');
    return !inactiveTasks || inactiveTasks.length === 0;
  }

  onDeleteBacklogItemClick()
  {
    this.deleteBacklogItemBtnClicked.emit();
  }
  onModifyBacklogItemClick()
  {
    this.modifyBacklogItemBtnClicked.emit();
  }
  onCreateTaskBtnClick()
  {
    this.createTaskBtnClicked.emit();
  }
  onModifyTaskBtnClick()
  {
    this.modifyTaskBtnClicked.emit();
  }
  onDeleteTaskBtnClick()
  {
    this.deleteTaskBtnClicked.emit();
  }
}
