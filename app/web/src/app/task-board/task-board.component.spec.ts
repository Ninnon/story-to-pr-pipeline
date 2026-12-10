import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { provideHttpClientTesting, HttpTestingController } from '@angular/common/http/testing';
import { TaskBoardComponent } from './task-board.component';

describe('TaskBoardComponent', () => {
  let fixture: ComponentFixture<TaskBoardComponent>;
  let httpMock: HttpTestingController;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [TaskBoardComponent],
      providers: [provideHttpClient(), provideHttpClientTesting()]
    }).compileComponents();

    fixture = TestBed.createComponent(TaskBoardComponent);
    httpMock = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpMock.verify();
  });

  it('loads tasks on init', () => {
    fixture.detectChanges();
    const req = httpMock.expectOne('http://localhost:5250/api/tasks');
    expect(req.request.method).toBe('GET');
    req.flush([
      {
        id: '11111111-1111-1111-1111-111111111111',
        title: 'Sample',
        status: 'Todo',
        assignee: 'Alex',
        createdAt: '2025-01-01T00:00:00Z'
      }
    ]);
    fixture.detectChanges();
    const compiled = fixture.nativeElement as HTMLElement;
    expect(compiled.querySelector('.task-title')?.textContent).toContain('Sample');
  });

  it('requests API with status filter', () => {
    fixture.detectChanges();
    httpMock.expectOne('http://localhost:5250/api/tasks').flush([]);

    const component = fixture.componentInstance;
    component.filterStatus = 'Done';
    component.onFiltersChanged();
    fixture.detectChanges();

    const req = httpMock.expectOne('http://localhost:5250/api/tasks?status=Done');
    expect(req.request.method).toBe('GET');
    req.flush([]);
  });
});