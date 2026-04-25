import { HttpClient, HttpParams, HttpEvent } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ApiResponse, ReconciliationInvoice, ReconciliationSummary } from '../models/reconciliation.models';
import { environment } from '../../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ReconciliationApiService {
  private readonly baseUrl = (environment && environment.apiBaseUrl) ? environment.apiBaseUrl + '/reconciliation' : 'https://localhost:7138/api/reconciliation';

  constructor(private readonly httpClient: HttpClient) {}

  getInvoices(pageNumber: number, pageSize: number): Observable<ReconciliationInvoice[]> {
    const params = new HttpParams().set('pageNumber', pageNumber).set('pageSize', pageSize);
    return this.httpClient
      .get<ApiResponse<ReconciliationInvoice[]>>(this.baseUrl, { params })
      .pipe(map((response) => response.data));
  }

  getSummary(pageNumber: number, pageSize: number): Observable<ReconciliationSummary> {
    const params = new HttpParams().set('pageNumber', pageNumber).set('pageSize', pageSize);
    return this.httpClient
      .get<ApiResponse<ReconciliationSummary>>(`${this.baseUrl}/summary`, { params })
      .pipe(map((response) => response.data));
  }

  // New: create a session for reconciliation
  createSession(payload: { clientName: string; gstin: string; pan?: string; financialYear: string; returnType: string }): Observable<{ sessionId: string }> {
    return this.httpClient.post<ApiResponse<{ sessionId: string }>>(`${this.baseUrl}/create-session`, payload).pipe(map((r) => r.data));
  }

  // New: upload files attached to a sessionId. Expects backend to accept multipart form data with query param sessionId
  uploadFiles(sessionId: string, files: File[]): Observable<HttpEvent<any>> {
    const url = (environment && environment.apiBaseUrl ? environment.apiBaseUrl : 'https://localhost:7138/api') + `/upload?sessionId=${encodeURIComponent(sessionId)}`;
    const form = new FormData();
    files.forEach((f) => form.append('files', f, f.name));
    return this.httpClient.post(url, form, { reportProgress: true, observe: 'events' });
  }
}
