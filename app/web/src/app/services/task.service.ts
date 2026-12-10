import { Injectable, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable } from 'rxjs';
import { CreateTaskRequest, TaskItem, TaskStatus } from '../models/task.model';

@Injectable({ providedIn: 'root' })
export class TaskService {
  private readonly http = inject(HttpClient);
  private readonly apiBase = 'http://localhost:5250/api/tasks';

  list(filters?: { status?: TaskStatus | 'All'; assignee?: string | 'All' }): Observable<TaskItem[]> {
    let params = new URLSearchParams();
    if (filters?.status && filters.status !== 'All') {
      params.set('status', filters.status);
    }
    if (filters?.assignee && filters.assignee !== 'All') {
      if (filters.assignee === 'Unassigned') {
        params.set('assignee', '');
      } else {
        params.set('assignee', filters.assignee);
      }
    }
    const query = params.toString();
    const url = query ? `${this.apiBase}?${query}` : this.apiBase;
    return this.http.get<TaskItem[]>(url);
  }

  create(request: CreateTaskRequest): Observable<TaskItem> {
    return this.http.post<TaskItem>(this.apiBase, request);
  }
}