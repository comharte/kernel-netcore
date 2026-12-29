# Comharte.Kernel.Components — Identity

Scoped identity model with ClaimsPrincipal-based authentication, typed claim lookup, and structured access-denied exceptions.

## Registration

Call `AddIdentityProvider` on `IServiceCollection` during app startup:

```csharp
services.AddIdentityProvider();
```

`AddIdentityProvider` is guard-registered — calling it more than once throws `ConfigurationException`.

The call registers three scoped services:
- `IdentityProvider` (concrete)
- `IIdentityProvider` → resolves the same `IdentityProvider` instance
- `IIdentity` → resolves `IIdentityProvider.GetIdentity()` at resolution time

## Authentication

Authenticate the scoped identity from a `ClaimsPrincipal` (e.g. in middleware):

```csharp
_identityProvider.Authenticate(httpContext.User);
```

For background jobs or system-initiated work:

```csharp
_identityProvider.AuthenticateSystem();
```

`TryAuthenticate` is a non-throwing variant — returns `false` when the principal resolves to `ANONYMOUS`:

```csharp
if (!_identityProvider.TryAuthenticate(httpContext.User))
{
    // principal had no identity type claim or was ANONYMOUS
}
```

Once authenticated, the identity is immutable for the lifetime of the scope. A second call to `Authenticate` or `AuthenticateSystem` throws `InternalServiceCriticalException`.

## IIdentity

`IIdentity` extends `IReadOnlyDictionary<string, StringValues>`. Keys are claim types; values are all values for that claim type.

| Property | Description |
|---|---|
| `IsAuthenticated` | `true` for any identity type other than `ANONYMOUS` |
| `IdentityType` | `IdentityType` enum value from the `IDENTITY_TYPE` claim |
| `GlobalId` | `Guid` from the `GLOBAL_ID` claim |

```csharp
var id = _identity.GlobalId;
var type = _identity.IdentityType;

if (_identity.TryGetValue(IdentityClaimTypes.ROLE, out var roles))
{
    // roles is StringValues — may contain multiple values
}
```

### IdentityType

| Value | Meaning |
|---|---|
| `ANONYMOUS` | Unauthenticated — `IsAuthenticated = false` |
| `USER` | Human user authenticated via token |
| `SERVICE` | Machine-to-machine service identity |
| `SYSTEM` | Internal system identity (e.g. background jobs) |

### Built-in identities

`Identity.ANONYMOUS` and `Identity.SYSTEM` are static singletons used internally by `IdentityProvider` as the initial state and for `AuthenticateSystem()` respectively.

## IdentityClaimTypes

Constant claim type keys used when building a `ClaimsPrincipal` for this system:

| Constant | Full key |
|---|---|
| `GLOBAL_ID` | `Comharte.Kernel.Identity.IdentityClaimTypes.GLOBAL_ID` |
| `IDENTITY_TYPE` | `Comharte.Kernel.Identity.IdentityClaimTypes.IDENTITY_TYPE` |
| `EMAIL` | `Comharte.Kernel.Identity.IdentityClaimTypes.EMAIL` |
| `NAME` | `Comharte.Kernel.Identity.IdentityClaimTypes.NAME` |
| `ROLE` | `Comharte.Kernel.Identity.IdentityClaimTypes.ROLE` |
| `PERMISSION` | `Comharte.Kernel.Identity.IdentityClaimTypes.PERMISSION` |
| `GROUP` | `Comharte.Kernel.Identity.IdentityClaimTypes.GROUP` |
| `ORGANIZATION` | `Comharte.Kernel.Identity.IdentityClaimTypes.ORGANIZATION` |
| `SUBSCRIPTION` | `Comharte.Kernel.Identity.IdentityClaimTypes.SUBSCRIPTION` |

A valid `ClaimsPrincipal` must include at least `GLOBAL_ID` (a `Guid`) and `IDENTITY_TYPE` (a valid `IdentityType` name). Missing or duplicate required claims throw `IdentityException` during construction.

## Authentication Callbacks

Register implementations of `IIdentityProviderAuthenticationCallback` to react when authentication occurs within the scope:

```csharp
services.AddScoped<IIdentityProviderAuthenticationCallback, MyAuditCallback>();
```

`OnAuthentication(IIdentity identity)` is called once after the identity is set, outside the authentication lock.

## ClaimsExtensions

`SearchClaims<TValueType>` searches a claim collection by type and converts matched values via `StringConverter`:

```csharp
var roles = httpContext.User.Claims.SearchClaims<string>(IdentityClaimTypes.ROLE);
var orgId = httpContext.User.Claims.SearchClaims<Guid>(IdentityClaimTypes.ORGANIZATION, IdentityClaimTypes.GROUP);
```

- Claim type matching is case-insensitive.
- Values that cannot be converted to `TValueType` are silently skipped.

## AccessDeniedException

Structured access-denied exception derived from `ServiceException`. The message is always formatted as `{RESOURCE}_ACCESS_DENIED`.

```csharp
throw new AccessDeniedException("Order");
// Message: "ORDER_ACCESS_DENIED"

throw new AccessDeniedException("Order", orderId);
// Message: "ORDER_ACCESS_DENIED", MessageParameters["Identifier"] = orderId.ToString()

throw new AccessDeniedException<Order>();
// Message: "ORDER_ACCESS_DENIED" — uses typeof(TResource).Name
```

## StringConverter

Extension methods on `string` for typed value conversion. Supported target types: `Guid`, `int`, `long`, `bool`, `DateTime`, `double`, `string`.

```csharp
var id = "3fa85f64-5717-4562-b3fc-2c963f66afa6".Convert<Guid>();

if ("42".TryConvert<int>(out var n))
{
    // n == 42
}
```

`Convert<TTarget>` throws `NotSupportedException` for unregistered types and propagates parse exceptions for invalid values. `TryConvert<TTarget>` returns `false` for both.

## IdentityException

`IdentityException` extends `AccessDeniedException` and is thrown by `Identity` when required claims are missing, duplicated, or contain an invalid `IdentityType` value.
