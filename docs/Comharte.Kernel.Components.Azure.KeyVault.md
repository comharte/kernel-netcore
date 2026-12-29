# Comharte.Kernel.Components — Azure.KeyVault

Adds Azure Key Vault as a configuration source during host startup. Secrets are mapped to `IConfiguration` keys using a prefix-stripping strategy, supporting multiple vaults with independent prefix sets.

## Registration

Call `AddAzureKeyVaultConfiguration` on `IHostApplicationBuilder` early in host setup, before `Build()`:

```csharp
builder.AddAzureKeyVaultConfiguration();
```

If the `AzureKeyVault` section is absent, the call is a no-op and returns without error — the component is fully opt-in via configuration. If the section is present but invalid, `ConfigurationException` is thrown.

When Key Vault is configured, `AddAzureKeyVaultConfiguration` also requires the `AzureIdentity` section — it calls `CreateAzureIdentityProvider()` internally and uses the `Default` identity's credentials.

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
  "AzureKeyVault": {
    "primary": {
      "VaultUri": "https://my-vault.vault.azure.net/",
      "Prefixes": ["MyApp--"]
    },
    "shared": {
      "VaultUri": "https://shared-vault.vault.azure.net/",
      "Prefixes": ["Shared--", "Common--"]
    }
  }
}
```

### AzureKeyVaultConfiguration

Each key in the `AzureKeyVault` section is an arbitrary vault name. Each entry is a `KeyVaultModel`:

| Field | Type | Description |
|---|---|---|
| `VaultUri` | `string` | Full Key Vault URI (required) |
| `Prefixes` | `List<string>` | Secret name prefixes to map to configuration keys; empty list loads all secrets without prefix stripping |

Validation rules:
- All dictionary keys must be non-empty — `EMPTY_VAULT_KEY`
- All `VaultUri` values must be non-empty — `EMPTY_VAULT_URI`

## Secret name mapping

Secrets are loaded by `AzureKeyVaultSecretManager` using the following rules:

- If a secret name matches exactly one prefix, the prefix is stripped and `--` is replaced with `:` (the configuration key delimiter).
- If a secret matches no prefix, the full secret name is used as the configuration key.
- If a secret matches more than one prefix, `InternalServiceCriticalException` is thrown.

The `--` delimiter in secret names separates configuration hierarchy levels. Examples:

| Secret name | Prefix | Configuration key |
|---|---|---|
| `MyApp--Database--ConnectionString` | `MyApp--` | `Database:ConnectionString` |
| `Shared--ApiKey` | `Shared--` | `ApiKey` |
| `UnprefixedSecret` | *(none)* | `UnprefixedSecret` |

Prefixes are matched case-insensitively. A trailing `--` is appended automatically if not already present.
