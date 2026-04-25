import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { ReconciliationUploadComponent } from './modules/reconciliation/components/reconciliation-upload.component';
import { CreateReconciliationComponent } from './modules/reconciliation/components/create-reconciliation.component';

const routes: Routes = [
  { path: '', redirectTo: 'reconciliation/create', pathMatch: 'full' },
  { path: 'reconciliation/create', component: CreateReconciliationComponent },
  { path: 'reconciliation/upload/:sessionId', component: ReconciliationUploadComponent },
  // legacy fallback: allow /reconciliation to go to create
  { path: 'reconciliation', redirectTo: 'reconciliation/create', pathMatch: 'full' }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
