
import { Component, inject } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { MsalService } from '@azure/msal-angular';

@Component({
  selector: 'app-main-layout',
  standalone: true,
  imports: [RouterOutlet, RouterLink, RouterLinkActive],
  templateUrl: './main-layout.html',
  styleUrl: './main-layout.css'
})
export class MainLayout {

  private readonly msalService = inject(MsalService);

  logout(): void {
    this.msalService.logoutPopup({
      mainWindowRedirectUri: '/'
    }).subscribe({
      error: (error) => console.error('Logout failed:', error)
    });
  }
}
