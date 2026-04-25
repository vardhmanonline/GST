import { Component } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs';
import { ReconciliationApiService } from '../services/reconciliation-api.service';

@Component({
  selector: 'app-reconciliation-upload',
  templateUrl: './reconciliation-upload.component.html'
})
export class ReconciliationUploadComponent {
  readonly form = this.formBuilder.group({
    returnType: ['GSTR2B', Validators.required],
    file: [null as File | null, Validators.required]
  });

  isSubmitting = false;
  progressPercent = 0;
  trackingId: string | null = null;

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly reconciliationApiService: ReconciliationApiService
  ) {}

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.item(0) ?? null;
    this.form.patchValue({ file });
  }

  submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    const file = this.form.controls.file.value;
    const returnType = this.form.controls.returnType.value ?? 'GSTR2B';
    if (!file) {
      return;
    }

    const extension = file.name.slice(file.name.lastIndexOf('.'));
    this.isSubmitting = true;
    this.progressPercent = 35;
    this.trackingId = null;

    this.reconciliationApiService
      .queueUpload(file.name, extension, returnType, file.size)
      .pipe(finalize(() => (this.isSubmitting = false)))
      .subscribe({
        next: (data) => {
          this.progressPercent = 100;
          this.trackingId = data.trackingId;
        },
        error: () => {
          this.progressPercent = 0;
        }
      });
  }
}
