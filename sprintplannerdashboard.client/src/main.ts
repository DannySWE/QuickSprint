import { platformBrowser, BrowserModule, bootstrapApplication } from '@angular/platform-browser';
import { provideBrowserGlobalErrorListeners, importProvidersFrom } from '@angular/core';
import { HttpClientModule, provideHttpClient, withInterceptors } from '@angular/common/http';
import { AppRoutingModule, routes } from './app/app-routing-module';
import { App } from './app/app';
import { provideRouter, withComponentInputBinding, withDebugTracing, withRouterConfig } from '@angular/router';
import { authInterceptor } from './app/core/auth/auth-interceptor';

bootstrapApplication(App, {
  providers: [
    importProvidersFrom(BrowserModule, HttpClientModule, AppRoutingModule),
    provideBrowserGlobalErrorListeners(),
    provideHttpClient(),
    provideRouter(routes,
      withComponentInputBinding(),
    withRouterConfig({paramsInheritanceStrategy: 'always'})),
    provideHttpClient(withInterceptors([authInterceptor]))

  ],
}).catch((err) => console.error(err));
