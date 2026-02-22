# Social Login Configuration

This guide explains how to set up OAuth providers (Google, GitHub, Microsoft) for social login in NoundryStarter.

## Overview

NoundryStarter uses **Noundry.Authnz** for OAuth 2.0 authentication. Social logins are optional but provide a convenient way for users to sign in without creating a password.

## General Setup

1. Configure your OAuth provider (instructions below)
2. Add credentials to your `.env` file
3. Restart the application
4. Social login buttons will appear on the Login page

---

## Google OAuth

### Step 1: Create a Google Cloud Project

1. Go to [Google Cloud Console](https://console.cloud.google.com/)
2. Click "Select a project" > "New Project"
3. Enter a project name and click "Create"

### Step 2: Configure OAuth Consent Screen

1. Navigate to "APIs & Services" > "OAuth consent screen"
2. Select "External" user type
3. Fill in the required fields:
   - App name: `NoundryStarter`
   - User support email: Your email
   - Developer contact: Your email
4. Click "Save and Continue"
5. Add scopes: `email`, `profile`, `openid`
6. Click "Save and Continue"

### Step 3: Create OAuth Credentials

1. Navigate to "APIs & Services" > "Credentials"
2. Click "Create Credentials" > "OAuth client ID"
3. Select "Web application"
4. Add authorized redirect URIs:
   - Development: `https://localhost:7100/oauth/callback/google`
   - Production: `https://yourdomain.com/oauth/callback/google`
5. Click "Create"
6. Copy the **Client ID** and **Client Secret**

### Step 4: Configure Environment

```env
GOOGLE_CLIENT_ID=your-client-id.apps.googleusercontent.com
GOOGLE_CLIENT_SECRET=your-client-secret
```

---

## GitHub OAuth

### Step 1: Register a New OAuth App

1. Go to [GitHub Developer Settings](https://github.com/settings/developers)
2. Click "OAuth Apps" > "New OAuth App"
3. Fill in the details:
   - Application name: `NoundryStarter`
   - Homepage URL: `https://localhost:7100`
   - Authorization callback URL: `https://localhost:7100/oauth/callback/github`
4. Click "Register application"

### Step 2: Get Credentials

1. You'll see the **Client ID** on the app page
2. Click "Generate a new client secret"
3. Copy the **Client Secret** (shown only once!)

### Step 3: Configure Environment

```env
GITHUB_CLIENT_ID=your-github-client-id
GITHUB_CLIENT_SECRET=your-github-client-secret
```

---

## Microsoft OAuth

### Step 1: Register Application in Azure AD

1. Go to [Azure Portal](https://portal.azure.com/)
2. Navigate to "Azure Active Directory" > "App registrations"
3. Click "New registration"
4. Fill in the details:
   - Name: `NoundryStarter`
   - Supported account types: "Accounts in any organizational directory and personal Microsoft accounts"
   - Redirect URI: `https://localhost:7100/oauth/callback/microsoft`
5. Click "Register"

### Step 2: Configure Authentication

1. Navigate to "Authentication" in your app registration
2. Under "Platform configurations", verify the redirect URI is added
3. Under "Implicit grant and hybrid flows", check:
   - Access tokens
   - ID tokens
4. Click "Save"

### Step 3: Create Client Secret

1. Navigate to "Certificates & secrets"
2. Click "New client secret"
3. Add a description and select an expiry
4. Click "Add"
5. Copy the **Value** (shown only once!)

### Step 4: Get Application ID

1. Navigate to "Overview"
2. Copy the **Application (client) ID**

### Step 5: Configure Environment

```env
MICROSOFT_CLIENT_ID=your-application-client-id
MICROSOFT_CLIENT_SECRET=your-client-secret-value
```

---

## Testing Social Logins

1. Start the application: `dotnet run`
2. Navigate to https://localhost:7100/Login
3. You should see social login buttons for configured providers
4. Click a provider button to test the OAuth flow

## Troubleshooting

### "redirect_uri_mismatch" Error

- Ensure the callback URL in your provider matches exactly:
  - Google: `https://localhost:7100/oauth/callback/google`
  - GitHub: `https://localhost:7100/oauth/callback/github`
  - Microsoft: `https://localhost:7100/oauth/callback/microsoft`

### Social Login Buttons Not Appearing

- Verify environment variables are set correctly
- Check that credentials are not empty in `.env`
- Restart the application after changing `.env`

### "Invalid client" Error

- Double-check your Client ID and Client Secret
- Ensure there are no extra spaces in the `.env` file
- For Google, verify the OAuth consent screen is configured

### Production Deployment

When deploying to production:

1. Update redirect URIs in all OAuth providers to use your production domain
2. Use environment variables or secrets management instead of `.env` files
3. Ensure HTTPS is properly configured
