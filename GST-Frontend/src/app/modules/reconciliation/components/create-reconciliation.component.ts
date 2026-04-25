import { Component, OnInit } from '@angular/core';
import { FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { MatSnackBar } from '@angular/material/snack-bar';
import { ReconciliationApiService } from '../services/reconciliation-api.service';

@Component({
  selector: 'app-create-reconciliation',
  standalone: false,
  templateUrl: './create-reconciliation.component.html',
  styleUrls: ['./create-reconciliation.component.scss']
})
export class CreateReconciliationComponent implements OnInit {
  clientForm!: FormGroup;
  financialYears = ['2022-23', '2023-24', '2024-25', '2025-26'];
  returnTypes = ['GSTR-1', 'GSTR-3B', 'GSTR-2A', 'GSTR-2B'];

  // GSTIN pattern: 15 chars (2 digits state code + 10 PAN chars + 1 entity + z + checksum)
  gstinPattern = /^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z][1-9A-Z]Z[0-9A-Z]$/i;

  loading = false;

  constructor(
    private fb: FormBuilder,
    private api: ReconciliationApiService,
    private router: Router,
    private snack: MatSnackBar
  ) {}

  ngOnInit(): void {
    this.clientForm = this.fb.group({
      clientName: ['', Validators.required],
      gstin: ['', [Validators.required, Validators.pattern(this.gstinPattern)]],
      pan: [''],
      financialYear: ['', Validators.required],
      returnType: ['', Validators.required]
    });
  }

  submit(): void {
    if (this.clientForm.invalid) {
      this.clientForm.markAllAsTouched();
      return;
    }

    this.loading = true;
    const payload = this.clientForm.value;
    this.api.createSession(payload).subscribe({
      next: (res) => {
        const sessionId = res.sessionId;
        sessionStorage.setItem('reconciliationSessionId', sessionId);
        this.snack.open('Session created', 'Close', { duration: 3000 });
        this.loading = false;
        this.router.navigate(['/reconciliation/upload', sessionId]);
      },
      error: () => {
        this.loading = false;
        this.snack.open('Failed to create session', 'Close', { duration: 4000 });
      }
    });
  }
}
