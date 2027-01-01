import { registerLocaleData } from '@angular/common';
import { ApplicationConfig, provideZoneChangeDetection } from '@angular/core';
import { LOCALE_ID } from '@angular/core';
import { provideHttpClient, withInterceptors } from '@angular/common/http';
import { provideRouter } from '@angular/router';
import { provideAnimationsAsync } from '@angular/platform-browser/animations/async';
import { providePrimeNG } from 'primeng/config';
import { MessageService } from 'primeng/api';

import { routes } from './app.routes';
import { apiErrorInterceptor } from './core/interceptors/api-error.interceptor';
import FreitasTheme from './core/theme/freitas-theme';

import localePtBr from '@angular/common/locales/pt';

registerLocaleData(localePtBr, 'pt-BR');

export const appConfig: ApplicationConfig = {
  providers: [
    provideZoneChangeDetection({ eventCoalescing: true }),
    provideRouter(routes),
    { provide: LOCALE_ID, useValue: 'pt-BR' },
    provideAnimationsAsync(),
    provideHttpClient(withInterceptors([apiErrorInterceptor])),
    providePrimeNG({ theme: { preset: FreitasTheme, options: { darkModeSelector: '.app-dark' } } }),
    MessageService
  ]
};
