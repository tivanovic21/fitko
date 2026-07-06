import { Routes } from '@angular/router';
import { requireUser } from './auth/auth.guard';
import { Dashboard } from './dashboard/dashboard';
import { Leaderboard } from './leaderboard/leaderboard';

export const routes: Routes = [
  {
    path: '',
    component: Leaderboard
  },
  {
    path: 'dashboard',
    component: Dashboard,
    canActivate: [requireUser]
  },
  {
    path: 'leaderboard',
    component: Leaderboard
  },
  {
    path: '**',
    redirectTo: ''
  }
];
