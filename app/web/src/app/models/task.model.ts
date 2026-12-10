export type TaskStatus = 'Todo' | 'InProgress' | 'Done';

export interface TaskItem {
  id: string;
  title: string;
  description?: string | null;
  status: TaskStatus;
  assignee?: string | null;
  createdAt: string;
}

export interface CreateTaskRequest {
  title: string;
  description?: string | null;
  status: TaskStatus;
  assignee?: string | null;
}