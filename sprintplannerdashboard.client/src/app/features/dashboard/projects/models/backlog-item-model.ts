import { TaskModel } from "./task-model";

export interface BacklogItemModel{
    publicId: string;
    title: string;
    status: string;
    description: string;
    storyPoints: number;
    sprintId: number | null;
    projectBoardId: number
    completionPercentage: number;
    tasks: TaskModel[];
}