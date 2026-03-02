import { Routes } from '@angular/router';
import { Login } from '../app/features/auth/login/login';
import { ProjectList } from './features/projects/project-list/project-list';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/auth/login/login').then(m => m.Login) },
  { path: 'projects', component: ProjectList },
  { path: '', redirectTo: 'projects', pathMatch: 'full' }
];