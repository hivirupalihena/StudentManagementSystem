import { Component, OnInit, inject } from '@angular/core';
import { RouterOutlet } from '@angular/router';
import { MsalService } from '@azure/msal-angular';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet],
  templateUrl: './app.html',
  styleUrl: './app.css'
})
export class App implements OnInit {

  private readonly msalService = inject(MsalService);

  ngOnInit(): void {

    // The redirect component handles this route separately.
    if (window.location.pathname !== '/redirect') {

      this.msalService.handleRedirectObservable().subscribe({
        next: (result) => {
          if (result?.account) {
            this.msalService.instance.setActiveAccount(result.account);
          }

          console.log('MSAL initialization completed:', result);
        },

        error: (error) => {
          console.error('MSAL initialization failed:', error);
        }
      });

    }
  }
}
