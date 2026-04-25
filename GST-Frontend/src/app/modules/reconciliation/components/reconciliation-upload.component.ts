import { Component, OnInit } from '@angular/core';
import { FormBuilder, Validators } from '@angular/forms';
import { finalize } from 'rxjs/operators';
import { ReconciliationApiService } from '../services/reconciliation-api.service';
import { ActivatedRoute } from '@angular/router';
import { HttpEvent, HttpEventType } from '@angular/common/http';
import { MatSnackBar } from '@angular/material/snack-bar';

@Component({
  selector: 'app-reconciliation-upload',
  standalone: false,
  templateUrl: './reconciliation-upload.component.html',
  styleUrls: ['./reconciliation-upload.component.scss']
})
export class ReconciliationUploadComponent implements OnInit {
  readonly form = this.formBuilder.group({
    returnType: ['GSTR2B', Validators.required]
  });

  isSubmitting = false;
  progressPercent = 0;
  trackingId: string | null = null;

  sessionId: string | null = null;
  selectedFiles: File[] = [];

  constructor(
    private readonly formBuilder: FormBuilder,
    private readonly reconciliationApiService: ReconciliationApiService,
    private readonly route: ActivatedRoute,
    private readonly snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.sessionId = this.route.snapshot.paramMap.get('sessionId') ?? sessionStorage.getItem('reconciliationSessionId');
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const files = input.files;
    this.selectedFiles = [];
    if (files) {
      for (let i = 0; i < files.length; i++) {
        const f = files.item(i);
        if (f) this.selectedFiles.push(f);
      }
    }
  }

  upload(): void {
    if (!this.sessionId) {
      this.snack.open('Missing sessionId. Create a session first.', 'Close', { duration: 3000 });
      return;
    }
    if (this.selectedFiles.length === 0) {
      this.snack.open('Select files to upload', 'Close', { duration: 3000 });
      return;
    }

    this.isSubmitting = true;
    this.progressPercent = 0;

    this.reconciliationApiService
      .uploadFiles(this.sessionId, this.selectedFiles)
      .pipe(finalize(() => (this.isSubmitting = false)))
      .subscribe({
        next: (event: HttpEvent<any>) => {
          if (event.type === HttpEventType.UploadProgress && event.total) {
            this.progressPercent = Math.round((100 * event.loaded) / event.total);
          } else if (event.type === HttpEventType.Response) {
            this.progressPercent = 100;
            this.snack.open('Upload complete', 'Close', { duration: 3000 });
          }
        },
        error: () => {
          this.progressPercent = 0;
          this.snack.open('Upload failed', 'Close', { duration: 4000 });
        }
      });
  }
}
