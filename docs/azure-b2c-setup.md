# Azure AD B2C Setup Guide

This guide walks through configuring Azure AD B2C for TenantHub (Task 5).
Complete this before Task 6 (auth middleware) so you have real client IDs to work with.

---

## Step 1 — Create the B2C Tenant

1. Go to [portal.azure.com](https://portal.azure.com)
2. Search for **Azure AD B2C** → **Create**
3. Select **Create a new Azure AD B2C Tenant**
4. Fill in:
   - Organization name: `TenantHub Dev`
   - Initial domain name: `tenanthubdev` → gives you `tenanthubdev.onmicrosoft.com`
   - Country/Region: your location
5. Click **Review + Create** → **Create**
6. Once created, switch to the new B2C directory (top-right directory switcher)

> B2C is free for the first 50,000 monthly active users.

---

## Step 2 — Register the API Application

1. In the B2C tenant, go to **App registrations** → **New registration**
2. Name: `tenanthub-api`
3. Supported account types: **Accounts in any identity provider or organizational directory**
4. Redirect URI: leave blank (API doesn't redirect)
5. Click **Register**
6. Note the **Application (client) ID** — this is your `ClientId` for the API

**Expose an API scope:**
1. Go to **Expose an API** → **Add a scope**
2. Set Application ID URI: `https://tenanthubdev.onmicrosoft.com/tenanthub-api`
3. Scope name: `access_as_user`
4. Admin consent display name: `Access TenantHub API`
5. Click **Add scope**

---

## Step 3 — Register the SPA Application

1. Go to **App registrations** → **New registration**
2. Name: `tenanthub-spa`
3. Supported account types: **Accounts in any identity provider**
4. Redirect URI: **Single-page application (SPA)** → `http://localhost:5173/auth/callback`
5. Click **Register**
6. Note the **Application (client) ID** — this is your frontend `ClientId`

**Add API permission:**
1. Go to **API permissions** → **Add a permission** → **My APIs**
2. Select `tenanthub-api` → check `access_as_user`
3. Click **Add permissions**
4. Click **Grant admin consent**

---

## Step 4 — Add Custom User Attribute

1. Go to **User attributes** → **Add**
2. Name: `TenantId`
3. Data type: `String`
4. Description: `TenantHub tenant identifier`
5. Click **Create**

---

## Step 5 — Create the Sign Up / Sign In User Flow

1. Go to **User flows** → **New user flow**
2. Select **Sign up and sign in** → **Recommended** version
3. Name: `B2C_1_signupsignin`
4. Identity providers: **Email signup**
5. User attributes to collect: `Display Name`, `Email Address`
6. Application claims to return:
   - ✅ Display Name
   - ✅ Email Addresses
   - ✅ User's Object ID
   - ✅ TenantId (custom attribute — appears as `extension_TenantId`)
7. Click **Create**

---

## Step 6 — Store Values in Configuration

Add to `src/TenantHub.API/appsettings.Development.json`:

```json
{
  "AzureAdB2C": {
    "Instance": "https://tenanthubdev.b2clogin.com",
    "Domain": "tenanthubdev.onmicrosoft.com",
    "TenantId": "<YOUR-B2C-DIRECTORY-TENANT-ID>",
    "ClientId": "<YOUR-tenanthub-api-CLIENT-ID>",
    "SignUpSignInPolicyId": "B2C_1_signupsignin",
    "Scopes": "access_as_user"
  }
}
```

Store the client secret using .NET User Secrets (never in appsettings):
```bash
cd src/TenantHub.API
dotnet user-secrets set "AzureAdB2C:ClientSecret" "<YOUR-SECRET>"
```

---

## Step 7 — Verify

1. In the B2C portal, go to your User Flow → **Run user flow**
2. Select `tenanthub-spa` as the application
3. Reply URL: `http://localhost:5173/auth/callback`
4. Click **Run user flow** — the hosted login page should open
5. Sign up with a test email
6. After login, copy the token and paste into [jwt.ms](https://jwt.ms)
7. Verify the token contains:
   - `sub` (user object ID)
   - `emails` (email address)
   - `name` (display name)
   - `extension_TenantId` (empty for now — set via API after tenant registration)

---

## Claim Mapping

| B2C claim | TenantHub usage |
|---|---|
| `sub` | `User.B2CObjectId` — links B2C identity to our User record |
| `emails[0]` | `User.Email` |
| `name` | `User.FullName` |
| `extension_TenantId` | Resolved to `TenantContext.TenantId` by middleware |
| `roles` or custom | `User.Role` — TenantAdmin / Employee |
