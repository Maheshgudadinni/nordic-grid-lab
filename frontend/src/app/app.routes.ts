import { Routes } from '@angular/router';
import { MeteringDashboardComponent } from './features/dashboard/metering-dashboard';

export const routes: Routes = [
  {
    path: '',
    component: MeteringDashboardComponent,
    title: 'Nordic Grid — Metering Points Dashboard',
  },
  {
    path: '**',
    redirectTo: '',
  },
];
