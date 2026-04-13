# UserManagementApi

A simple ASP.NET Core Web API sample for user management with JWT access tokens, refresh tokens and password reset via email. Intended as a minimal demo to explore authentication, authorization, token handling and basic user CRUD operations.

Key features
- Register and login users using hashed passwords (ASP.NET Core `PasswordHasher<T>`).
- Issue JWT access tokens and refresh tokens.
- Refresh access tokens using refresh tokens (single-use refresh tokens are revoked when used).
- Password reset flow: create a time-limited reset token and send it via email.
- Role-based authorization for protected endpoints.

Tech stack
- .NET 10
- C# 14
- ASP.NET Core Web API
- Entity Framework Core (ApplicationDbContext)

Project layout (not exhaustive)
- `Controllers/UserController.cs` - user endpoints: register, login, refresh, logout, password reset, list users
- `Data/ApplicationDbContext.cs` - EF Core DbContext and entity sets
- `Models/Entities` - `UserModel`, refresh/reset token entities
- `Services` - `TokenService`, `EmailService`, `UserService` (password hashing helper)
- `UserManagementApi.Tests` - unit tests for controller behavior

Running the project
1. Ensure .NET 10 SDK is installed.
2. Configure any required settings (see "Configuration") and the database provider in `ApplicationDbContext`.
3. From the repository root run:

   dotnet build
   dotnet run --project UserManagementApi

Running tests

   dotnet test

Configuration
- Secrets and configuration (JWT signing key, SMTP settings) should be stored securely (environment variables or a secret store). Do NOT commit secrets to source control.
- The sample project expects an EF Core provider to be configured. For local development, you can use SQLite or LocalDB and update `ApplicationDbContext` configuration.

Endpoints (examples)
- POST `/api/user/register` - register a new user (body or form data parameters: `username`, `password`, `email`, `role`)
- POST `/api/user/login` - login and receive `accessToken` and `refreshToken`
- POST `/api/user/refresh` - exchange `refreshToken` for a new pair
- POST `/api/user/logout` - revoke a refresh token (requires Authorization)
- POST `/api/user/forgotpassword` - create and email a reset token
- POST `/api/user/resetpassword` - reset a password using a reset token
- GET `/api/user/users` - list users (requires role `1`)
- GET `/api/user/GetUserDetails?userId={id}` - get details for self or admin

Security notes
- Refresh tokens in this sample are single-use and stored server-side and revoked after use; this is safer than stateless long-lived refresh tokens.
- Always use TLS in production.
- Use secure key management for JWT signing keys (Key Vault / environment variables) and rotate keys periodically.
- Validate and rate-limit endpoints involved in authentication and password reset to reduce abuse.

Contributing
- Open a PR with a clear description and tests for behavioral changes. Keep changes small and focused.

License
- Add a license file as appropriate for your repository.
