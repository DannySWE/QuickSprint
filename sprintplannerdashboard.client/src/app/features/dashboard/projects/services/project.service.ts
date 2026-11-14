import { HttpClient, httpResource } from '@angular/common/http';
import { computed, inject, Service, signal } from '@angular/core';
import { ProjectModel } from '../models/project-model';
import { Observable, tap } from 'rxjs';
import { BacklogItemModel } from '../models/backlog-item-model';
import { ProjectBoardModel } from '../models/project-board-model';
import { SprintModel } from '../models/sprint-model';
import { CreateProjectModel } from '../models/create-project-model';
import { UpdateProjectModel } from '../models/update-project-model';
import { CreateProjectBoardModel } from '../models/create-project-board-model';
import { UpdateProjectBoardModel } from '../models/update-project-board-model';
import { CreateSprintModel } from '../models/create-sprint-model';
import { UpdateSprintModel } from '../models/update-sprint-model';
import { CreateBacklogItemModel } from '../models/create-backlog-item-model';
import { UpdateBacklogItemModel } from '../models/update-backlog-item-model';
import { CreateTaskModel } from '../models/create-task-model';
import { UpdateTaskModel } from '../models/update-task-model';

@Service()
export class ProjectService {

    http = inject(HttpClient);
    private baseProjectUrl = '/api/projects';
    private baseBacklogItemsUrl = '/api/backlogitems';
    private baseProjectBoardUrl = '/api/projectboards';
    private baseSprintUrl = '/api/sprints';
    private baseTasktUrl = '/api/tasks';

    selectedProjectPublicId = signal<string | null>(null);
    selectedBacklogItemPublicId = signal<string | null>(null);
    selectedProjectBoardPublicId = signal<string | null>(null);
    selectedSprintPublicId = signal<string | null>(null);
    selectedTaskId = signal<string | null>(null);

    //Resources
    projectsResource = httpResource<ProjectModel[]>(() => (
        {url: this.baseProjectUrl, method: 'GET'}),
        { defaultValue: [] },);

    selectedProjectResource = httpResource<ProjectModel>(() => {
        const id = this.selectedProjectPublicId()
        if(!id)
            return undefined;

        return {
            url: this.baseProjectUrl + `/${id}`,
            method: 'GET'};
    });

    backlogItemResource = httpResource<BacklogItemModel[]>(() => (
        {url: this.baseBacklogItemsUrl, method: 'GET'}),
        { defaultValue: [] },);

    selectedBacklogItemResource = httpResource<BacklogItemModel>(() => {
        if(!this.selectedBacklogItemPublicId())
            return undefined;

        return {
            url: this.baseBacklogItemsUrl + `/${this.selectedBacklogItemPublicId()}`,
            method: 'GET'
        };
    });

    selectedProjectBoardResource = httpResource<ProjectBoardModel>(() => {
        const id = this.selectedProjectBoardPublicId()
        if(!id)
            return undefined;

        return {
            url: this.baseProjectBoardUrl + `/${id}`,
            method: 'GET'
        };
    });

    selectedSprintResource = httpResource<SprintModel>(() => {
        const id = this.selectedSprintPublicId()
        if(!id)
            return undefined;

        return {
            url: this.baseSprintUrl + `/${this.selectedSprintPublicId()}`,
            method: 'GET'
        };
    });

    // Create Functions
    createProject(project: CreateProjectModel)
    {
        console.log(project);
        return this.http.post<CreateProjectModel>(this.baseProjectUrl, project);
    }

    createProjectBoard(projectBoard: CreateProjectBoardModel){
        console.log(projectBoard);
        return this.http.post<CreateProjectBoardModel>(this.baseProjectUrl + `/${this.selectedProjectPublicId()}/projectboards`, projectBoard);
    }

    createSprint(sprint: CreateSprintModel){
        console.log(sprint);
        return this.http.post<CreateSprintModel>(this.baseProjectBoardUrl + `/${this.selectedProjectBoardPublicId()}/sprints`, sprint);
    }

    createBacklogItem(backlogItem: CreateBacklogItemModel){
        console.log(backlogItem);
        return this.http.post<CreateBacklogItemModel>(this.baseSprintUrl + `/${this.selectedSprintPublicId()}/backlogitems`, backlogItem);
    }
    createTask(task: CreateTaskModel){
        console.log(task);
        return this.http.post<CreateBacklogItemModel>(this.baseBacklogItemsUrl + `/${this.selectedBacklogItemPublicId()}/tasks`, task);
    }

    // Delete Functions
    deleteProject()
    {
        if(!this.selectedProjectPublicId())
        {
            console.log('No project public id found')
            return;
        }
            
        return this.http.delete(this.baseProjectUrl + `/${this.selectedProjectPublicId()}`);
    }

    deleteProjectBoard()
    {
        if(!this.selectedProjectBoardPublicId())
        {
            console.log('No project public id found')
            return;
        }
        return this.http.delete(this.baseProjectBoardUrl + `/${this.selectedProjectBoardPublicId()}`);
    }

    deleteSprint()
    {
        if(!this.selectedSprintResource.value())
        {
            console.log('No sprint found')
            return;
        }
        return this.http.delete(this.baseSprintUrl + `/${this.selectedSprintResource.value()?.publicId}`);
    }

    deleteBacklogItem()
    {
        if(!this.selectedBacklogItemResource.value())
        {
            console.log('No backlog item found')
            return;
        }
        return this.http.delete(this.baseBacklogItemsUrl + `/${this.selectedBacklogItemPublicId()}`);
    }

    deleteTask()
    {
        if(!this.selectedTaskId())
        {
            console.log('No task found or selected')
            return;
        }
        return this.http.delete(this.baseTasktUrl + `/${this.selectedTaskId()}`);
    }

    // Update Functions
    patchProject(updatedProject: UpdateProjectModel){
        if(!this.selectedProjectPublicId())
        {
            console.log('No project public id found')
            return;
        }
        return this.http.patch(this.baseProjectUrl + `/${this.selectedProjectPublicId()}`, updatedProject);
    }

    patchProjectBoard(updatedProjectBoard: UpdateProjectBoardModel){
        if(!this.selectedProjectBoardPublicId() || !this.selectedProjectPublicId())
        {
            console.log('No project board or project public id found');
            return;
        }
        return this.http.patch(this.baseProjectUrl + `/${this.selectedProjectPublicId()}/projectboards/${this.selectedProjectBoardPublicId()}`, updatedProjectBoard);
    }

    patchSprint(updatedSprint: UpdateSprintModel)
    {
        if(!this.selectedSprintResource.value())
        {
            console.log('No sprint found')
            return;
        }
        return this.http.patch(this.baseSprintUrl + `/${this.selectedSprintResource.value()?.publicId}`, updatedSprint);
    }
    patchBacklogItem(updatedBacklogItem: UpdateBacklogItemModel)
    {
        if(!this.selectedBacklogItemResource.value())
        {
            console.log('No sprint found')
            return;
        }
        return this.http.patch(this.baseBacklogItemsUrl + `/${this.selectedBacklogItemPublicId()}`, updatedBacklogItem);
    }

    patchTask(updatedTask: UpdateTaskModel){
        console.log(updatedTask);
        return this.http.patch<UpdateTaskModel>(this.baseTasktUrl + `/${this.selectedTaskId()}`, updatedTask);
    }
    
}
