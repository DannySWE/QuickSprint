import { BacklogItemModel } from "./backlog-item-model";

export interface SprintModel{
    id: number;
    name: string;
    goal: string;
    projectBoardId: number;
    backlogItems: BacklogItemModel[];
    status: string;
    publicId: string;
    startDate: Date;
    endDate: Date;
    capacityStoryPoints: number;
    committedStoryPoints: number;
    completedStoryPoints: number;
    createdAt: Date;
    updatedAt: Date;
}