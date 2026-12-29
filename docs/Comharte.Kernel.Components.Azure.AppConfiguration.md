# Comharte.Kernel.Components — Azure.AppConfiguration

Adds Azure App Configuration as a configuration source during host startup, with optional key prefix filtering, label filtering, and Key Vault reference resolution.

## Registration

Call `AddAzureAppConfiguration` on `IHostApplicationBuilder` early in host setup, before `Build()`:

```csharp
builder.AddAzureAppConfiguration();
```

If the `AzureAppConfiguration` section is absent, the call is a no-op and returns without error — the component is fully opt-in via configuration. If the section is present but invalid (e.g. empty endpoint), `ConfigurationException` is thrown.

When App Configuration is enabled, `AddAzureAppConfiguration` also requires the `AzureIdentity` section — it calls `CreateAzureIdentityProvider()` internally and uses the `Default` identity's credentials. The same credentials are passed to Key Vault for secret reference resolution.

## Configuration

```json
{
  "AzureIdentity": {
    "Default": {
      "AuthType": "WorkloadIdentity",
      "TenantId": "00000000-0000-0000-0000-000000000000",
      "ClientId": "00000000-0000-0000-0000-000000000001"
    }
  },
  "AzureAppConfiguration": {
    "Endpoint": "https://my-store.azconfig.io",
    "Filters": []
  }
}
```

### AzureAppConfigurationConfiguration

| Field | Type | Description |
|---|---|---|
| `Endpoint` | `string` | Azure App Configuration endpoint URI (required) |
| `Filters` | `List<FilterConfiguration>` | Key/label filters; empty list loads all keys with no label |

### FilterConfiguration

| Field | Type | Description |
|---|---|---|
| `Key` | `string?` | Key prefix filter. Only keys starting with this prefix are loaded. Trailing `/` is stripped automatically. If omitted, all keys are selected. |
| `Label` | `string?` | Label filter. If omitted, `LabelFilter.Null` is used (unlabelled keys only). |

When a `Key` prefix is set, that prefix (with trailing `/`) is automatically trimmed from the loaded configuration keys so they map cleanly to `IConfiguration` paths.

## Key / Label filter examples

```json
{
  "AzureAppConfiguration": {
    "Endpoint": "https://my-store.azconfig.io",
    "Filters": [
      { "Key": "MyApp", "Label": "Production" },
      { "Key": "Shared" }
    ]
  }
}
```

| App Config key | Filter | IConfiguration key |
|---|---|---|
| `MyApp/Database/ConnectionString` | `Key: MyApp`, `Label: Production` | `Database/ConnectionString` |
| `Shared/ApiKey` | `Key: Shared`, no label | `ApiKey` |

## Key Vault references

Key Vault secret references stored in App Configuration are resolved automatically using the `Default` Azure identity credentials. No additional configuration is required.
