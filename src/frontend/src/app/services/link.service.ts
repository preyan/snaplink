import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { environment } from '../../environments/environment';
import {
  CreateLinkRequest,
  LinkStatsResponse,
  PagedLinksResponse,
  ProblemDetails,
  ShortLinkResponse,
} from '../models/link.models';

export class LinkApiError extends Error {
  constructor(
    message: string,
    public status: number,
    public problem?: ProblemDetails,
  ) {
    super(message);
  }
}

@Injectable({ providedIn: 'root' })
export class LinkService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = environment.apiBaseUrl.replace(/\/$/, '');

  create(request: CreateLinkRequest) {
    return this.http
      .post<ShortLinkResponse>(`${this.baseUrl}/api/links`, request)
      .pipe(catchError((error) => this.handleError(error)));
  }

  list(page = 1, pageSize = 20) {
    return this.http
      .get<PagedLinksResponse>(`${this.baseUrl}/api/links`, { params: { page, pageSize } })
      .pipe(catchError((error) => this.handleError(error)));
  }

  stats(code: string) {
    return this.http
      .get<LinkStatsResponse>(`${this.baseUrl}/api/links/${encodeURIComponent(code)}/stats`)
      .pipe(catchError((error) => this.handleError(error)));
  }

  delete(code: string) {
    return this.http
      .delete(`${this.baseUrl}/api/links/${encodeURIComponent(code)}`, { observe: 'response' })
      .pipe(catchError((error) => this.handleError(error)));
  }

  private handleError(error: HttpErrorResponse) {
    const problem = error.error as ProblemDetails | undefined;
    if ([400, 404, 409, 410, 429].includes(error.status)) {
      return throwError(
        () =>
          new LinkApiError(
            problem?.detail || problem?.title || 'Request failed',
            error.status,
            problem,
          ),
      );
    }
    return throwError(
      () =>
        new LinkApiError(
          problem?.detail || 'Unable to reach the SnapLink API',
          error.status || 0,
          problem,
        ),
    );
  }
}
