export type ReconciliationStatus = 'Matched' | 'Mismatched' | 'MissingInPortal' | 'MissingInBooks';

export interface ReconciliationInvoice {
  invoiceId: string;
  gstin: string;
  invoiceNumber: string;
  invoiceDate: string;
  totalAmount: number;
  taxAmount: number;
  status: ReconciliationStatus;
  isItcEligible: boolean;
}

export interface ReconciliationSummary {
  totalInvoices: number;
  matchedCount: number;
  mismatchedCount: number;
  missingInPortalCount: number;
  missingInBooksCount: number;
  itcEligibleAmount: number;
}

export interface ApiResponse<T> {
  success: boolean;
  data: T;
  message: string;
}
