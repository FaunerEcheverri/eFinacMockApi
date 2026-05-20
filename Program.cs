using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using eFinacMockApi;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.WebHost.UseUrls("http://localhost:5200");

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

// ── Constantes JWT ────────────────────────────────────────────────────────────
const string JwtSecret = "eFinacMockSecretKey2026!";

SymmetricSecurityKey GetSigningKey() =>
    new(Encoding.UTF8.GetBytes(JwtSecret));

string GenerateToken(string username)
{
    var credentials = new SigningCredentials(GetSigningKey(), SecurityAlgorithms.HmacSha256);
    var token = new JwtSecurityToken(
        claims: [new Claim(ClaimTypes.Name, username)],
        expires: DateTime.UtcNow.AddHours(24),
        signingCredentials: credentials);
    return new JwtSecurityTokenHandler().WriteToken(token);
}

bool ValidateToken(string? authHeader)
{
    if (string.IsNullOrWhiteSpace(authHeader) || !authHeader.StartsWith("Bearer "))
        return false;

    var token = authHeader["Bearer ".Length..];
    try
    {
        new JwtSecurityTokenHandler().ValidateToken(token, new TokenValidationParameters
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            IssuerSigningKey = GetSigningKey(),
            ClockSkew = TimeSpan.Zero
        }, out _);
        return true;
    }
    catch
    {
        return false;
    }
}

// ── POST /api/v1/Auth/login ───────────────────────────────────────────────────
app.MapPost("/api/v1/Auth/login", (LoginRequest req) =>
{
    if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
        return Results.Ok(new { success = false, token = (string?)null, message = "Credenciales inválidas" });

    return Results.Ok(new { success = true, token = GenerateToken(req.Username), message = (string?)null });
});

// ── GET /api/v1/investmentreports/offshore-bonus ──────────────────────────────
app.MapGet("/api/v1/investmentreports/offshore-bonus", (HttpRequest request,
    int? companyId, string? startDate, string? endDate) =>
{
    if (!ValidateToken(request.Headers.Authorization))
        return Results.Unauthorized();

    var error = ValidateReportParams(companyId, startDate, endDate);
    if (error is not null) return Results.BadRequest(new { message = error });

    var rng = new Random();
    int count = rng.Next(4, 9);
    var result = MockData.Bonos
        .OrderBy(_ => rng.Next())
        .Take(count)
        .Select(b => new
        {
            instrumentIdentifier = b.InstrumentIdentifier,
            instrumentType       = b.InstrumentType,
            concept              = b.Concept,
            instrumentValue      = b.InstrumentValue,
            currencyType         = b.CurrencyType
        });

    return Results.Ok(result);
});

// ── GET /api/v1/investmentreports/forwards-divisas ────────────────────────────
app.MapGet("/api/v1/investmentreports/forwards-divisas", (HttpRequest request,
    int? companyId, string? startDate, string? endDate) =>
{
    if (!ValidateToken(request.Headers.Authorization))
        return Results.Unauthorized();

    var error = ValidateReportParams(companyId, startDate, endDate);
    if (error is not null) return Results.BadRequest(new { message = error });

    var rng = new Random();
    int count = rng.Next(4, 9);
    var result = MockData.Forwards
        .OrderBy(_ => rng.Next())
        .Take(count)
        .Select(f => new
        {
            instrumentIdentifier = f.InstrumentIdentifier,
            forwardType          = f.ForwardType,
            settlement           = f.Settlement,
            position             = f.Position,
            nature               = f.Nature,
            currency             = f.Currency
        });

    return Results.Ok(result);
});

app.Run();

// ── Helpers ───────────────────────────────────────────────────────────────────
static string? ValidateReportParams(int? companyId, string? startDate, string? endDate)
{
    if (companyId is null or <= 0)
        return "companyId es requerido y debe ser mayor a 0.";
    if (string.IsNullOrWhiteSpace(startDate))
        return "startDate es requerido.";
    if (string.IsNullOrWhiteSpace(endDate))
        return "endDate es requerido.";
    if (!DateOnly.TryParse(endDate, out var end))
        return "endDate tiene formato inválido. Use yyyy-MM-dd.";
    if (end > DateOnly.FromDateTime(DateTime.UtcNow))
        return "endDate no puede ser una fecha futura.";
    if (!DateOnly.TryParse(startDate, out var start))
        return "startDate tiene formato inválido. Use yyyy-MM-dd.";
    if (end < start)
        return "endDate no puede ser anterior a startDate.";

    return null;
}

record LoginRequest(string? Username, string? Password, int? ExternalSystemId);
