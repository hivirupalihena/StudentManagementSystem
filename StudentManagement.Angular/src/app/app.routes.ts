
import { Routes } from '@angular/router';
import { MsalGuard } from '@azure/msal-angular';

import { Login } from './pages/login/login';
import { Redirect } from './redirect/redirect';
import { MainLayout } from './layouts/main-layout/main-layout';

import { Dashboard } from './pages/dashboard/dashboard';
import { StudentList } from './features/students/components/student-list/student-list';
import { SubjectList } from './features/subjects/components/subject-list/subject-list';
import { EnrollmentPage } from './features/enrollments/components/enrollment-page/enrollment-page';

export const routes: Routes = [
  {
    path: 'redirect',
    component: Redirect
  },
  {
    path: '',
    component: Login,
    pathMatch: 'full'
  },
  {
    path: '',
    component: MainLayout,
    canActivate: [MsalGuard],
    children: [
      {
        path: 'dashboard',
        component: Dashboard
      },
      {
        path: 'students',
        component: StudentList
      },
      {
        path: 'subjects',
        component: SubjectList
      },
      {
        path: 'enrollments',
        component: EnrollmentPage
      },
      {
        path: '',
        redirectTo: 'dashboard',
        pathMatch: 'full'
      }
    ]
  },
  {
    path: '**',
    redirectTo: ''
  }
];
