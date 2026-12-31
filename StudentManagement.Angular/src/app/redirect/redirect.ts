import { Component, OnInit } from '@angular/core';

import {
  broadcastResponseToMainFrame
} from '@azure/msal-browser/redirect-bridge';

@Component({
  selector: 'app-redirect',
  standalone: true,
  template: '<p>Processing authentication...</p>'
})
export class Redirect implements OnInit {

  ngOnInit(): void {
    broadcastResponseToMainFrame().catch((error: Error) => {
      console.error(
        'Error broadcasting authentication response:',
        error
      );
    });
  }
}
