import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { HomeComponent } from './features/home/home.component';
import { DashboardComponent } from './features/dashboard/dashboard.component';
import { RegisterComponent } from './features/user/register/register.component';
import { authGuard } from './core/auth/auth-guard';
import { ProjectListComponent } from './features/dashboard/projects/pages/project-list/project-list.component';
import { ProjectDetailComponent } from './features/dashboard/projects/pages/project-detail/project-detail.component';
import { ProjectBoardDetailComponent } from './features/dashboard/projects/pages/project-board-detail/project-board-detail.component';
import { BacklogItemDetailsComponent } from './features/dashboard/projects/pages/backlog-item-details/backlog-item-details.component';
import { ProjectCreateComponent } from './features/dashboard/projects/pages/project-create/project-create.component';
import { ProjectModifyComponet } from './features/dashboard/projects/pages/project-modify/project-modify.componet';
import { ProjectBoardCreateComponent } from './features/dashboard/projects/pages/project-board-create/project-board-create.component';
import { ProjectBoardModifyComponent } from './features/dashboard/projects/pages/project-board-modify/project-board-modify.component';
import { SprintCreateComponent } from './features/dashboard/projects/pages/sprint-create/sprint-create.component';
import { SprintModifyComponent } from './features/dashboard/projects/pages/sprint-modify/sprint-modify.component';
import { BacklogItemCreateComponent } from './features/dashboard/projects/pages/backlog-item-create/backlog-item-create.component';
import { BacklogItemModifyComponent } from './features/dashboard/projects/pages/backlog-item-modify/backlog-item-modify.component';
import { TaskCreateComponent } from './features/dashboard/projects/pages/task-create/task-create.component';
import { TaskModifyComponent } from './features/dashboard/projects/pages/task-modify/task-modify.component';
import { ErrorComponent } from './features/dashboard/error/error.component';

export const routes: Routes = [
  {
    path: '',
    redirectTo: 'home',
    pathMatch: 'full'
  },
  {
    path: 'home',
    children:[
      {path:'', component: HomeComponent},
      {path:'register', component: RegisterComponent}
    ]
  },
  {
    path: 'dashboard',
    canActivateChild: [authGuard],
    canActivate: [authGuard],
    data: {claimReq: (c: any) => c.role == "User" || c.role == "Admin"},
    component: DashboardComponent,
    children: [
      {
        path: 'error',
        component: ErrorComponent
      },
      {
        path: 'projects',
        component: ProjectListComponent,
      },
      {
        path: 'projects/detail/:projectPublicId',
        component: ProjectDetailComponent,
      },
      {
        path: 'projects/detail/:projectPublicId/projectboard/:projectBoardPublicId',
        component: ProjectBoardDetailComponent
      },
      {
        path: 'projects/create',
        component: ProjectCreateComponent
      },
      {
        path: 'projects/detail/:projectPublicId/modify',
        component: ProjectModifyComponet
      },
      {
        path: 'projects/projectboards/create',
        component: ProjectBoardCreateComponent
      },
      {
        path: 'projects/projectboards/create',
        component: ProjectBoardCreateComponent
      },
      {
      path: 'projects/detail/:projectPublicId/projectboard/:projectBoardPublicId/modify',
      component: ProjectBoardModifyComponent,
      },
      {
      path: 'projects/detail/:projectPublicId/projectboard/:projectBoardPublicId/sprint/create',
      component: SprintCreateComponent,
      },
      {
      path: 'projects/detail/:projectPublicId/projectboard/:projectBoardPublicId/sprint/:sprintPublicId/modify',
      component: SprintModifyComponent,
      },
      {
      path: 'projects/detail/:projectPublicId/projectboard/:projectBoardPublicId/sprint/:sprintPublicId/backlogitem/create',
      component: BacklogItemCreateComponent,
      },
      {
        path: 'backlogitem/:backlogItemPublicId',
        children: [
        {
          path: "",
          component: BacklogItemDetailsComponent
        },
        {
          path: "modify",
          component: BacklogItemModifyComponent
        },
        {
          path: "task/create",
          component: TaskCreateComponent
        },
        {
          path: "task/:taskId/modify",
          component: TaskModifyComponent
        }
    ]
  }
  ]
  }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule { }
