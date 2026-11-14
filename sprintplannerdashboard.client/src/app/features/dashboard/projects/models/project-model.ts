import { ProjectBoardModel } from "./project-board-model"

export interface ProjectModel{
    name: string
    publicId: string
    projectOwnerId: string
    boards: ProjectBoardModel[]
}