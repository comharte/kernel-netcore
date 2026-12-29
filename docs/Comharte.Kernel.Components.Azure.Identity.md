# Comharte.Kernel.Components — Azure.Identity

Singleton Azure credential provider supporting Default, WorkloadIdentity, ManagedIdentity, and ClientCertificate authentication. Multiple named identities can be configured; `Default` is always required.

## Registration

Call `AddAzureIdentity` on `IServiceCollection` during app startup:

```csharp
services.AddAzureIdentity(configuration);
```

`AddAzureIdentity` is guard-registered — calling it more than once throws `ConfigurationException`. The `AzureIdentity` configuration section is required; a missing section throws `ConfigurationException` at startup.

Three singleton services are registered:
- `AzureIdentityProvider` (concrete)
- `IAzureIdentityProvider` → resolves the same `AzureIdentityProvider` instance
- `IAzureIdentity` → resolves `IAzureIdentityProvider.Default`

### Direct factory (without DI)

```csharp
var provider = configuration.CreateAzureIdentityProvider();
```

Reads, validates, and constructs the provider directly from `IConfiguration` — useful for console apps or pre-host startup code.

## Configuration

Add an `AzureIdentity` section to `appsettings.json`. Each key names an identity; a `Default` entry is mandatory.

```json
{
  "AzureIdentity": {
    "Default": {
      "AuthType": "WorkloadIdentity",
      "TenantId": "00000000-0000-0000-0000-000000000000",
      "ClientId": "00000000-0000-0000-0000-000000000001"
    },
    "storage-account": {
      "AuthType": "ManagedIdentity",
      "ClientId": "00000000-0000-0000-0000-000000000002"
    }
  }
}
```

### IdentityModel

| Field | Type | Required by | Description |
|---|---|---|---|
| `AuthType` | `string` | all | See supported auth types below |
| `TenantId` | `string` | WorkloadIdentity, ClientCertificate | Azure AD tenant ID |
| `ClientId` | `string?` | WorkloadIdentity, ClientCertificate, ManagedIdentity (user-assigned) | Application or managed identity client ID |
| `ClientCertificatePath` | `string` | ClientCertificate | Certificate source path (see certificate providers) |
| `ClientSecret` | `string` | — | Reserved for future use |

### Auth types

| AuthType | Credential | Notes |
|---|---|---|
| `Default` | `DefaultAzureCredential` | Uses the Azure SDK default chain |
| `WorkloadIdentity` | `WorkloadIdentityCredential` | Requires `TenantId` and `ClientId` |
| `ManagedIdentity` | `ManagedIdentityCredential` | System-assigned if `ClientId` is empty; user-assigned otherwise |
| `ClientCertificate` | `ClientCertificateCredential` | Requires `TenantId`, `ClientId`, and `ClientCertificatePath` |

## Certificate providers

`ClientCertificatePath` is a `|`-delimited string: `<Provider>|<param1>|<param2>`.

| Provider | Format | Description |
|---|---|---|
| `File` | `File\|<path>` | Loads a certificate from the file system |
| `KeyVault` | `KeyVault\|<vaultUrl>\|<certName>` | Downloads from Azure Key Vault using the `Default` identity |
| `Store` | `Store\|<StoreLocation>\|<SubjectName>` | Loads from the Windows/OS certificate store |

Examples:
```
File|/etc/certs/app.pfx
KeyVault|https://my-vault.vault.azure.net/|my-cert
Store|LocalMachine|CN=MyApp
```

## IAzureIdentity

```csharp
// Inject the default identity directly
var token = await _azureIdentity.GetTokenAsync("https://storage.azure.com/.default", cancellationToken);

// Or request a self token (requires ClientId in config)
var selfToken = await _azureIdentity.GetSelfTokenAsync(cancellationToken);

// Access the raw TokenCredential for SDK clients
var blobClient = new BlobServiceClient(uri, _azureIdentity.Credentials);
```

`GetSelfTokenAsync` uses `{ClientId}/.default` as the scope. If `ClientId` is not configured it throws `InternalServiceCriticalException`.

## IAzureIdentityProvider

`IAzureIdentityProvider` extends `IReadOnlyDictionary<string, IAzureIdentity>`, keyed by the names defined in configuration.

```csharp
var defaultIdentity = _provider.Default;
var storageIdentity = _provider["storage-account"];
```
