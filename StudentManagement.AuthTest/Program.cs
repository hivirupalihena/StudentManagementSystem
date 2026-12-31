
using Microsoft.Identity.Client;

var tenantId = "4c1f8692-b5b7-46f5-bc82-2330d59a738d";
var clientId = "90f41a9f-3009-463d-b96d-22f6e9b0577c";

var scopes = new[]
{
    "api://f4a78018-2f39-4c40-9129-ba2920c74cfb/access_as_user"
};

var app = PublicClientApplicationBuilder
    .Create(clientId)
    .WithAuthority(
        AzureCloudInstance.AzurePublic,
        tenantId)
    .WithRedirectUri("http://localhost")
    .Build();

try
{
    var result = await app
        .AcquireTokenInteractive(scopes)
        .ExecuteAsync();

    Console.WriteLine("Access token acquired successfully!");
    Console.WriteLine();
    Console.WriteLine(result.AccessToken);
}
catch (MsalException ex)
{
    Console.WriteLine($"Authentication failed: {ex.Message}");
}
