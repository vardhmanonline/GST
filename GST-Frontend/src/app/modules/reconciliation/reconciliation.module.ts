import { CommonModule } from '@angular/common';
import { NgModule } from '@angular/core';
import { ReactiveFormsModule } from '@angular/forms';
import { MaterialModule } from '../../material.module';

import { ReconciliationUploadComponent } from './components/reconciliation-upload.component';
import { CreateReconciliationComponent } from './components/create-reconciliation.component';

@NgModule({
  declarations: [ReconciliationUploadComponent, CreateReconciliationComponent],
  imports: [CommonModule, ReactiveFormsModule, MaterialModule],
  exports: [ReconciliationUploadComponent, CreateReconciliationComponent]
})
export class ReconciliationModule {}
