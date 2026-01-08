# 🔐 Security Policy

## Sensitive Information

This project requires database credentials and connection strings. **Never commit sensitive information** to the repository.

### Protected Files

The following files contain credentials and are **excluded from Git**:

```
✅ .gitignored (Safe):
- src/GMovie.GraphQL/appsettings.json
- tools/DataImporter/appsettings.json
- db/connection_string.txt
- frontend/.env.local
```

### Template Files (Safe to Commit)

Use these template files to set up your local environment:

```
✅ Safe to commit:
- src/GMovie.GraphQL/appsettings.example.json
- tools/DataImporter/appsettings.example.json
- db/connection_string.example.txt
- README.md
```

## Initial Setup

1. **Copy template files:**
   ```bash
   # GraphQL API
   cd src/GMovie.GraphQL
   copy appsettings.example.json appsettings.json
   
   # DataImporter
   cd tools/DataImporter
   copy appsettings.example.json appsettings.json
   
   # Database
   cd db
   copy connection_string.example.txt connection_string.txt
   ```

2. **Update with your credentials:**
   - Replace `YOUR_USERNAME` with your SQL Server username
   - Replace `YOUR_PASSWORD` with your SQL Server password

## Best Practices

### Development Environment

✅ **DO:**
- Use `appsettings.json` for local development (gitignored)
- Use `appsettings.example.json` as template (committed)
- Use strong passwords
- Keep credentials in local files only

❌ **DON'T:**
- Commit `appsettings.json` with real credentials
- Hardcode credentials in source code
- Share credentials in chat/email
- Use default passwords in production

### Production Environment

For production deployments, use secure credential management:

#### Option 1: Environment Variables
```bash
export ConnectionStrings__GMovieDb="Server=...;Password=...;"
```

#### Option 2: Azure Key Vault
```csharp
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

#### Option 3: .NET Secret Manager (Development)
```bash
cd src/GMovie.GraphQL
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:GMovieDb" "Server=...;Password=..."
```

## SQL Server Security

### Recommended: Windows Authentication (Production)

Replace SQL Authentication with Windows Authentication:

```json
{
  "ConnectionStrings": {
    "GMovieDb": "Server=localhost;Database=GMovieDb;Integrated Security=true;TrustServerCertificate=true;"
  }
}
```

### SQL Authentication (Development Only)

If using SQL Authentication:
- Use strong passwords (minimum 12 characters)
- Include uppercase, lowercase, numbers, and special characters
- Don't use default passwords like `sa` or `Password123`

## Reporting Security Issues

If you discover a security vulnerability:

1. **DO NOT** create a public GitHub issue
2. Email the maintainers directly
3. Include:
   - Description of the vulnerability
   - Steps to reproduce
   - Potential impact
   - Suggested fix (if any)

## Credentials Checklist

Before committing code, verify:

- [ ] No passwords in source code
- [ ] No connection strings with real credentials
- [ ] `appsettings.json` is gitignored
- [ ] Only `appsettings.example.json` is committed
- [ ] README includes setup instructions
- [ ] All team members have been notified of security practices

## Additional Security Measures

### HTTPS/TLS (Production)
```json
{
  "Kestrel": {
    "Endpoints": {
      "Https": {
        "Url": "https://*:5001"
      }
    }
  }
}
```

### CORS Configuration
Review and restrict CORS in production:
```csharp
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("https://your-domain.com")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});
```

### Database Connection Encryption
For production, enable encryption:
```
Server=...;Encrypt=true;TrustServerCertificate=false;
```

---

**Remember:** Security is everyone's responsibility. When in doubt, ask before committing!

