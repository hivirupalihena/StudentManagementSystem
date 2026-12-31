import { Component, inject, signal } from '@angular/core';
import { Router } from '@angular/router';

import {
  MsalService,
  MsalBroadcastService
} from '@azure/msal-angular';

import { InteractionStatus } from '@azure/msal-browser';

import { filter, take } from 'rxjs';

import { API_SCOPE } from '../../core/auth/msal-config';

@Component({
  selector: 'app-login',
  standalone: true,
  templateUrl: './login.html',
  styleUrl: './login.css'
})
export class Login {

  private readonly msalService = inject(MsalService);
  private readonly msalBroadcastService = inject(MsalBroadcastService);
  private readonly router = inject(Router);

  readonly isLoading = signal(false);
  readonly errorMessage = signal('');

  login(): void {

    if (this.isLoading()) return;

    this.isLoading.set(true);
    this.errorMessage.set('');

    this.msalBroadcastService.inProgress$
      .pipe(
        filter(status => status === InteractionStatus.None),
        take(1)
      )
      .subscribe({

        next: () => {

          this.msalService.loginPopup({
            scopes: [API_SCOPE]
          }).subscribe({

            next: (result) => {

              if (!result.account) {
                this.errorMessage.set(
                  'Microsoft did not return a user account.'
                );

                this.isLoading.set(false);
                return;
              }

              this.msalService.instance.setActiveAccount(result.account);

              this.isLoading.set(false);

              this.router.navigateByUrl('/dashboard');
            },

            error: (error) => {
              console.error('Login failed:', error);

              this.errorMessage.set(
                error instanceof Error
                  ? error.message
                  : 'Unable to sign in.'
              );

              this.isLoading.set(false);
            }

          });
        }
      });
  }
}
