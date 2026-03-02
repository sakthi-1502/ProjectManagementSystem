import { ChangeDetectorRef, Component, OnInit } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ProjectService } from '../../../core/services/project.service';

@Component({
  selector: 'app-project-list',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './project-list.html'
})
export class ProjectList implements OnInit {

  projects: any[] = [];
  pageNumber = 1;
  pageSize = 5;

  constructor(private projectService: ProjectService, private cdr: ChangeDetectorRef) {}

  ngOnInit(): void {
    this.loadProjects();
  }

  loadProjects() {
    this.projectService.getProjects(this.pageNumber, this.pageSize)
      .subscribe((res: any) => {
        this.projects = res;
        this.cdr.detectChanges();
      });
  }

  nextPage() {
    this.pageNumber++;
    this.loadProjects();
  }

  prevPage() {
    if (this.pageNumber > 1) {
      this.pageNumber--;
      this.loadProjects();
    }
  }
}