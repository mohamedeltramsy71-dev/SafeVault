# SafeVault Security Course Assignment

<!--
SECURITY SUMMARY BLOCK:
- Vulnerabilities Identified: SQL Injection, XSS, weak password storage, missing authorization.
- Fixes Applied: Parameterized queries via EF Core LINQ, BCrypt hashing, JWT + RBAC, input sanitization, security headers.
- How Copilot Assisted: Copilot generated the validation logic, JWT setup, RBAC attributes, and test cases.
-->

| Aspect | Details |
| --- | --- |
| **Vulnerabilities Identified** | **SQL Injection** (via concatenated raw SQL), **Cross-Site Scripting (XSS)** (via raw input persistence), **Weak Password Storage** (plaintext/MD5), **Missing/Broken Authorization** (lack of RBAC or user segregation). |
| **Fixes Applied** | **EF Core LINQ queries** (parameterization), **BCrypt.Net-Next password hashing**, **JWT Token Authentication** + **Role-Based Access Control (RBAC)**, **HTML/Script Sanitization Service**, **Global Security Headers Middleware**. |
| **How Copilot Assisted** | Copilot generated regex-based input validation rules, JWT Token validation configurations, Swashbuckle Swagger security scheme definition, and automated xUnit unit and integration tests (using WebApplicationFactory with SQLite in-memory). |

---

## Project Structure

- `SafeVault.Api`: The ASP.NET Core Web API project.
  - `Models/`: Entity models (`User`, `SecretNote`).
  - `Data/`: `SafeVaultDbContext` managing SQLite database and user seeding.
  - `Services/`: `ValidationService` (input validation & XSS sanitization) and `NotesService`.
  - `Middleware/`: `SecurityHeadersMiddleware` implementing security response headers.
  - `Controllers/`: `AuthController` (sign-up, login, JWT) and `NotesController` (notes management under auth/RBAC policies).
  - `Program.cs`: Setup configurations for DB connection, security middleware, JWT validation, and Swagger UI.
- `SafeVault.Tests`: The xUnit test suite containing integration and unit security tests.
  - `SafeVaultWebApplicationFactory.cs`: Setup for SQLite in-memory context for tests.
  - `InputValidationTests.cs`: Verifies input validation rules and HTML script tag removal.
  - `SqlInjectionTests.cs`: Asserts that SQL Injection payloads in login return `401 Unauthorized`.
  - `AuthTests.cs`: Tests user registration and login workflows.
  - `RbacTests.cs`: Asserts RBAC restriction rules on notes endpoints.

---

## How to Run

### Prerequisite
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Run the Web API
1. Navigate to the API directory:
   ```bash
   cd SafeVault.Api
   ```
2. Run the application:
   ```bash
   dotnet run
   ```
3. The API will start and the SQLite database (`safevault.db`) will be automatically created and seeded.
4. Access Swagger UI at `https://localhost:<port>/swagger` (check console logs for the exact port) to interact with the endpoints.

### Seeded Accounts
- **Admin**: Username: `admin`, Password: `Admin123!` (Role: `Admin`)
- **User**: Username: `user`, Password: `User123!` (Role: `User`)

### Run the Tests
1. Navigate back to the solution root:
   ```bash
   cd ..
   ```
2. Run the tests:
   ```bash
   dotnet test SafeVault.slnx
   ```
