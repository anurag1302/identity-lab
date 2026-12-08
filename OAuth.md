# Identity Federation Lab: ZITADEL + Auth0

## 1. Objective

This lab explores identity federation using **ZITADEL as an upstream OpenID Connect (OIDC) Identity Provider** and **Auth0 as an identity broker**.

The goal is to understand how an application can authenticate users through Auth0 while the actual user authentication is performed by an external identity provider.

#### Visual Representation

```mermaid

flowchart LR
    subgraph IDP["Upstream IdP - ZITADEL"]
        REG["OIDC Client Registration<br/>Client ID + Secret<br/>Auth0 Callback URL"]
    end

    subgraph A0["Auth0 - Identity Broker"]
        CONN["Enterprise OIDC Connection<br/>Issuer URL<br/>Client ID + Secret"]
        APP["Downstream Applications"]
        CONN --> APP
    end

    REG <-->|OIDC trust relationship| CONN

```

| Configuration                       | What it establishes                                    |
| ----------------------------------- | ------------------------------------------------------ |
| Register Auth0 at the IdP           | IdP trusts Auth0 as an OIDC client                     |
| Register IdP as an Auth0 connection | Auth0 knows how to authenticate users through that IdP |

> [!info] IMP
> **One relationship, configured from both sides.**

## 2. Architecture

```text
                    User
                     |
                     v
              Application
                     |
                     | OIDC / OAuth 2.0
                     v
                   Auth0
              (Identity Broker)
                     |
                     | OIDC Federation
                     v
                 ZITADEL
             (Upstream IdP)
                     |
                     v
               User Directory
             Alice / Bob / Charlie
```

**Responsibilities:**

- **ZITADEL:** Maintains user accounts and authenticates users.
- **Auth0:** Connects to ZITADEL, brokers authentication, and issues tokens to downstream applications.
- **Application:** Uses Auth0 for authentication and obtains tokens for accessing protected resources.
- **API:** Acts as a resource server and validates access tokens issued for it.

### High Level Diagram

```mermaid

flowchart TD
    U[User / Browser]

    subgraph APP["Your Applications"]
        SPA[React SPA]
        MVC[ASP.NET Core MVC]
        API[.NET Web API]
    end

    subgraph AUTH0["Auth0 - Identity Broker"]
        CONN[Enterprise OIDC Connection]
        TOKENS[Auth0 Token Issuer]
        USERS[Auth0 User Profiles]
    end

    subgraph ZITADEL["ZITADEL - Upstream Identity Provider"]
        OIDC[OIDC Application]
        DIR[User Directory]
        AUTH[User Authentication]
    end

    U --> SPA
    U --> MVC

    SPA -->|OIDC + Authorization Code / PKCE| AUTH0
    MVC -->|OIDC + Authorization Code| AUTH0

    CONN <-->|OIDC Federation| OIDC
    OIDC --> AUTH
    AUTH <--> DIR

    AUTH0 --> USERS
    AUTH0 --> TOKENS

    TOKENS -->|Access Token| API
    API -->|Validate token| TOKENS

```

### Authentication Sequence Diagram

```mermaid

sequenceDiagram
    actor User
    participant App as Application
    participant Auth0
    participant Z as ZITADEL

    User->>App: Access application
    App->>Auth0: Redirect to authorize endpoint
    Auth0->>Z: Redirect for authentication
    Z->>User: Display login page
    User->>Z: Enter credentials
    Z->>Z: Authenticate user
    Z-->>Auth0: Return authorization response
    Auth0->>Auth0: Resolve federated user
    Auth0-->>App: Return authorization response
    App->>Auth0: Exchange code for tokens
    Auth0-->>App: ID Token + Access Token
    App-->>User: Complete login

```

## 3. ZITADEL Configuration

The following components were created in ZITADEL.

| Setting               | Configuration           |
| --------------------- | ----------------------- |
| Instance              | `YOUR_ZITADEL_INSTANCE` |
| Organization          | `YOUR_ORGANIZATION`     |
| Project               | `Auth0 Federation Lab`  |
| Application           | `Auth0 Federation`      |
| Protocol              | OpenID Connect          |
| Authentication method | CODE                    |
| Users                 | Alice, Bob, Charlie     |

### OIDC Application Settings

**Redirect URI**

```text
https://YOUR_AUTH0_DOMAIN/login/callback
```

**Post Logout Redirect URI**

```text
https://YOUR_AUTH0_DOMAIN/logout
```

**OIDC Discovery URL**

```text
https://YOUR_ZITADEL_INSTANCE/.well-known/openid-configuration
```

ZITADEL generated a Client ID and Client Secret for the application.

These credentials allow Auth0 to communicate with ZITADEL as an OIDC client.

> Note: ZITADEL's `CODE` authentication method refers to client authentication. It should not be confused with the OAuth 2.0 Authorization Code grant.

## 4. Auth0 Configuration

An Enterprise OpenID Connect connection was created in Auth0.

| Setting               | Configuration                   |
| --------------------- | ------------------------------- |
| Connection name       | `zitadel`                       |
| Connection type       | Enterprise                      |
| Protocol              | OpenID Connect                  |
| Discovery URL         | ZITADEL OIDC discovery endpoint |
| Client ID             | ZITADEL-generated Client ID     |
| Client Secret         | ZITADEL-generated Client Secret |
| Communication channel | Back Channel                    |

The `zitadel` connection was enabled for Auth0's default application.

This allows the application to use ZITADEL as an upstream identity provider through Auth0.

## 5. How Authentication Works

The expected authentication flow is:

1. A user accesses an application.
2. The application redirects the user to Auth0.
3. Auth0 redirects the user to ZITADEL through the configured OIDC connection.
4. ZITADEL authenticates the user.
5. ZITADEL redirects the user back to Auth0.
6. Auth0 processes the upstream identity information.
7. Auth0 creates or identifies the corresponding federated user profile.
8. Auth0 completes authentication with the downstream application and issues the appropriate tokens.

The user's password is entered at ZITADEL. It is not shared with Auth0.

## 6. Federated User Profiles

After testing the connection, federated user profiles were visible in Auth0.

A federated identity is associated with its upstream identity provider and connection.

An illustrative Auth0 user profile might contain:

```json
{
  "user_id": "oidc|YOUR_CONNECTION|UPSTREAM_USER_ID",
  "identities": [
    {
      "user_id": "UPSTREAM_USER_ID",
      "provider": "oidc",
      "connection": "YOUR_CONNECTION",
      "isSocial": false
    }
  ]
}
```

The identifiers serve different purposes:

- `user_id`: Auth0's user identifier.
- `identities[0].user_id`: Identifier received from the upstream identity provider.
- `provider`: The identity provider type.
- `connection`: The Auth0 connection associated with the identity.

This demonstrates how Auth0 maintains a relationship between its user profile and the upstream identity.

## 7. Current Progress

The following has been configured and tested:

- Created a ZITADEL instance and organization.
- Created a project and OIDC application.
- Created test users in ZITADEL.
- Configured an Enterprise OIDC connection in Auth0.
- Configured Auth0 with ZITADEL's OIDC discovery endpoint and client credentials.
- Enabled the connection for an Auth0 application.
- Successfully tested the upstream connection.
- Observed federated user profiles in Auth0.

**Important:** The successful connection test verifies the upstream connection and authentication. A complete application login and downstream token flow will be tested separately.

## 8. Concepts Explored

- OAuth 2.0 vs OpenID Connect
- Identity Provider and Relying Party
- Identity federation
- Identity brokering
- Upstream and downstream identity providers
- OIDC Discovery
- Client ID and Client Secret
- Federated user profiles
- Just-in-Time (JIT) user provisioning

## 9. Next Steps

The next phase will introduce actual applications and APIs:

1. Create a React SPA.
2. Integrate the SPA with Auth0 using Authorization Code Flow with PKCE.
3. Create an ASP.NET Core MVC application and integrate it with Auth0.
4. Create a .NET Web API.
5. Configure the API as an Auth0 resource server.
6. Protect API endpoints using access-token validation.
7. Explore scopes, permissions, claims, roles, and authorization.
8. Inspect the tokens and protocol exchanges at each stage.

The objective is to understand the complete identity federation flow through practical implementation and protocol-level inspection.
