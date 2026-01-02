# OIdentNetLib Client Sample

Sample client application demonstrating OAuth 2.1 / OIDC flows.

## Overview

This sample application shows how to consume an OIdentNetLib-powered authorization server as a client.

## Features (Planned)

- Authorization Code Flow with PKCE
- Device Authorization Flow
- Token refresh
- UserInfo endpoint consumption
- ID Token validation

## Prerequisites

- .NET 8.0 SDK or later
- Running instance of oident-sample-aspnetcore

## Getting Started

```bash
# Restore dependencies
dotnet restore

# Run the client
dotnet run
```

The client will start at `https://localhost:5002`.

## Configuration

See `appsettings.json` for configuration options including:

- Authorization server URL
- Client ID and redirect URIs
- Requested scopes

## Flows Demonstrated

### Authorization Code Flow with PKCE

1. User clicks "Login"
2. Redirected to authorization server
3. User authenticates and consents
4. Authorization code returned
5. Code exchanged for tokens

### Device Authorization Flow

1. Application requests device code
2. User navigates to verification URL
3. User enters code and authenticates
4. Application polls for token
5. Token received after approval

## Project Structure

```
oident-sample-client/
├── Program.cs              # Application entry point
├── appsettings.json        # Configuration
└── Pages/                  # UI pages
```

## License

MIT - See LICENSE file
