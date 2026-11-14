import { BacklogItemModel } from "./backlog-item-model"
import { SprintModel } from "./sprint-model"

export interface ProjectBoardModel
{
    publicId: string
    name: string
    projectId: number
    columns: string[]
    sprints: SprintModel[]
    backlogItems: BacklogItemModel[]

}