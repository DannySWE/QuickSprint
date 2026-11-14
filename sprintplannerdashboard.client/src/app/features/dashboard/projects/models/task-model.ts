export interface TaskModel{
    id: string;
    title: string;
    inProgress: boolean;
    complete: boolean;
    estimatedHoursForCompletion: number;
    backlogItemId: number;
}