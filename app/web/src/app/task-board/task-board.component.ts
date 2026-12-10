import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TaskItem, TaskStatus } from '../models/task.model';
import { TaskService } from '../services/task.service';

@Component({
  selector: 'app-task-board',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './task-board.component.html',
  styleUrl: './task-board.component.css'
})
export class TaskBoardComponent implements OnInit {
  private readonly taskService = inject(TaskService);

  tasks = signal<TaskItem[]>([]);
  allTasksForAssignees = signal<TaskItem[]>([]);
  loading = signal(true);
  error = signal<string | null>(null);

  newTitle = '';
  newAssignee = '';
  newStatus: TaskStatus = 'Todo';

  filterStatus: TaskStatus | 'All' = 'All';
  filterAssignee: string | 'All' = 'All';

  readonly statuses: TaskStatus[] = ['Todo', 'InProgress', 'Done'];

  ngOnInit(): void {
    this.refresh();
  }

  assigneeOptions(): string[] {
    const names = new Set(
      this.allTasksForAssignees()
        .map((t) => t.assignee)
        .filter((a): a is string => !!a && a.trim().length > 0)
    );
    return [...names].sort((a, b) => a.localeCompare(b));
  }

  hasUnassigned(): boolean {
    return this.allTasksForAssignees().some((t) => !t.assignee?.trim());
  }

  onFiltersChanged(): void {
    this.refresh();
  }

  refresh(): void {
    this.loading.set(true);
    this.error.set(null);
    this.taskService.list({ status: this.filterStatus, assignee: this.filterAssignee }).subscribe({
      next: (tasks) => {
        this.tasks.set(tasks);
        if (this.filterStatus === 'All' && this.filterAssignee === 'All') {
          this.allTasksForAssignees.set(tasks);
        }
        this.loading.set(false);
      },
      error: () => {
        this.error.set('Could not load tasks. Is the API running on http://localhost:5250?');
        this.loading.set(false);
      }
    });
  }

  addTask(): void {
    const title = this.newTitle.trim();
    if (!title) {
      return;
    }

    this.taskService
      .create({
        title,
        assignee: this.newAssignee.trim() || null,
        status: this.newStatus,
        description: null
      })
      .subscribe({
        next: (created) => {
          this.tasks.update((list) => [...list, created]);
          this.allTasksForAssignees.update((list) => [...list, created]);
          this.newTitle = '';
          this.newAssignee = '';
          this.newStatus = 'Todo';
        },
        error: () => this.error.set('Failed to create task.')
      });
  }

  statusLabel(status: TaskStatus): string {
    return status === 'InProgress' ? 'In progress' : status;
  }
}