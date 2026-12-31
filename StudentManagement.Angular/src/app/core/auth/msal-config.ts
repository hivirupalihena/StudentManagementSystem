
import {
  IPublicClientApplication,
  PublicClientApplication,
  BrowserCacheLocation,
  InteractionType
} from '@azure/msal-browser';

import {
  MsalGuardConfiguration,
  MsalInterceptorConfiguration
} from '@azure/msal-angular';

// Microsoft Entra application identifiers
export const TENANT_ID = '4c1f8692-b5b7-46f5-bc82-2330d59a738d';

export const CLIENT_ID = '90f41a9f-3009-463d-b96d-22f6e9b0577c';

export const API_SCOPE =
  'api://f4a78018-2f39-4c40-9129-ba2920c74cfb/access_as_user';

// Backend API URL
export const API_BASE_URL = 'https://localhost:7289/api';

export function MSALInstanceFactory(): IPublicClientApplication {
  return new PublicClientApplication({
    auth: {
      clientId: CLIENT_ID,
      authority: `https://login.microsoftonline.com/${TENANT_ID}`,
      redirectUri: 'http://localhost:4200/redirect',
      postLogoutRedirectUri: 'http://localhost:4200/redirect'
    },
    cache: {
      cacheLocation: BrowserCacheLocation.SessionStorage
    }
  });
}

// Configuration for route protection
export function MSALGuardConfigFactory(): MsalGuardConfiguration {
  return {
    interactionType: InteractionType.Popup,
    authRequest: {
      scopes: [API_SCOPE]
    }
  };
}

// Configuration for automatically attaching access tokens
export function MSALInterceptorConfigFactory(): MsalInterceptorConfiguration {
  const protectedResourceMap = new Map<string, Array<string>>();

  protectedResourceMap.set(
    `${API_BASE_URL}/*`,
    [API_SCOPE]
  );

  return {
    interactionType: InteractionType.Popup,
    protectedResourceMap
  };
}
