import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { MessageService } from 'primeng/api';
import { catchError, throwError } from 'rxjs';

export const apiErrorInterceptor: HttpInterceptorFn = (request, next) => {
  const messages = inject(MessageService);
  return next(request).pipe(catchError((error: HttpErrorResponse) => {
    if (request.url.endsWith('/health')) return throwError(() => error);

    const detail = error.error?.detail ?? error.error?.title ?? 'Não foi possível comunicar com a API.';
    messages.add({ severity: 'error', summary: `Erro ${error.status || 'de conexão'}`, detail, life: 5000 });
    return throwError(() => error);
  }));
};