import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { map, Observable } from 'rxjs';
import { ApiResponse, ReconciliationInvoice, ReconciliationSummary } from '../models/reconciliation.models';

@Injectable({ providedIn: 'root' })
export class ReconciliationApiService {
  private readonly baseUrl = '/api/reconciliation';

  constructor(private readonly httpClient: HttpClient) {}

  getInvoices(pageNumber: number, pageSize: number): Observable<ReconciliationInvoice[]> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    return this.httpClient
      .get<ApiResponse<ReconciliationInvoice[]>>(this.baseUrl, { params })
      .pipe(map((response) => response.data));
  }

  getSummary(pageNumber: number, pageSize: number): Observable<ReconciliationSummary> {
    const params = new HttpParams()
      .set('pageNumber', pageNumber)
      .set('pageSize', pageSize);

    return this.httpClient
      .get<ApiResponse<ReconciliationSummary>>(`${this.baseUrl}/summary`, { params })
      .pipe(map((response) => response.data));
  }

  queueUpload(fileName: string, fileType: string, returnType: string, fileSizeInBytes: number): Observable<{ trackingId: string }> {
    return this.httpClient
      .post<ApiResponse<{ trackingId: string }>>(`${this.baseUrl}/upload`, {
        fileName,
        fileType,
        returnType,
        fileSizeInBytes
      })
      .pipe(map((response) => response.data));
  }
}
