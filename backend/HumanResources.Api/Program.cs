using HumanResources.Api.Models;
using HumanResources.Api.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

builder.Services.AddSingleton<PasswordHasher>();
builder.Services.AddSingleton<UserStore>();
builder.Services.AddSingleton<TokenService>();
builder.Services.AddSingleton<HrWorkspaceService>();

var app = builder.Build();

await app.Services.GetRequiredService<UserStore>().EnsureSeedUserAsync();

app.UseCors("Frontend");

app.MapGet("/", () => Results.Ok(new
{
    Name = "HumanResourcesCodex API",
    Status = "Running"
}));

app.MapGet("/api/health", () => Results.Ok(new
{
    Status = "Healthy",
    CheckedAt = DateTimeOffset.UtcNow
}));

app.MapPost("/api/auth/login", async (
    LoginRequest request,
    UserStore users,
    PasswordHasher passwordHasher,
    TokenService tokenService) =>
{
    if (string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Password))
    {
        return Results.BadRequest(new ErrorResponse("Email and password are required."));
    }

    var user = await users.FindByEmailAsync(request.Email);

    if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
    {
        return Results.Unauthorized();
    }

    var issuedToken = tokenService.CreateToken(user);

    return Results.Ok(new LoginResponse(
        issuedToken.Value,
        issuedToken.ExpiresAt,
        UserProfile.From(user)));
});

app.MapGet("/api/auth/me", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService) =>
{
    var user = await GetAuthenticatedUserAsync(request, users, tokenService);

    return user is null
        ? Results.Unauthorized()
        : Results.Ok(UserProfile.From(user));
});

app.MapGet("/api/employees", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService) =>
{
    var user = await GetAuthenticatedUserAsync(request, users, tokenService);

    if (user is null)
    {
        return Results.Unauthorized();
    }

    var employees = new[]
    {
        new EmployeeSummary(1001, "Aylin Demir", "People Operations", "HR Specialist", "Active"),
        new EmployeeSummary(1002, "Mert Kaya", "Engineering", "Frontend Developer", "Active"),
        new EmployeeSummary(1003, "Selin Arslan", "Finance", "Payroll Analyst", "On Leave"),
        new EmployeeSummary(1004, "Can Yildiz", "Operations", "Facilities Coordinator", "Active")
    };

    return Results.Ok(employees);
});

app.MapGet("/api/hr/data-source", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetDataSourceStatus()));
});

app.MapGet("/api/hr/leave-requests", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetLeaveRequests()));
});

app.MapGet("/api/hr/overtime-requests", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetOvertimeRequests()));
});

app.MapGet("/api/hr/visa-document-requests", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetVisaDocumentRequests()));
});

app.MapGet("/api/hr/payment-requests", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetPaymentRequests()));
});

app.MapGet("/api/hr/upcoming-birthdays", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetUpcomingBirthdays()));
});

app.MapGet("/api/hr/employee-distribution", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetEmployeeDistribution()));
});

app.MapGet("/api/hr/official-holidays", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetOfficialHolidays()));
});

app.MapGet("/api/hr/leave-info", async (
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    HrWorkspaceService hrWorkspace) =>
{
    return await RequireAuthenticatedAsync(
        request,
        users,
        tokenService,
        () => Results.Ok(hrWorkspace.GetLeaveInfo()));
});

app.Run();

static async Task<IResult> RequireAuthenticatedAsync(
    HttpRequest request,
    UserStore users,
    TokenService tokenService,
    Func<IResult> action)
{
    var user = await GetAuthenticatedUserAsync(request, users, tokenService);

    return user is null
        ? Results.Unauthorized()
        : action();
}

static async Task<UserRecord?> GetAuthenticatedUserAsync(
    HttpRequest request,
    UserStore users,
    TokenService tokenService)
{
    var token = GetBearerToken(request);

    if (token is null)
    {
        return null;
    }

    var principal = tokenService.ValidateToken(token);

    return principal is null
        ? null
        : await users.FindByIdAsync(principal.UserId);
}

static string? GetBearerToken(HttpRequest request)
{
    const string bearerPrefix = "Bearer ";
    var authorization = request.Headers.Authorization.ToString();

    return authorization.StartsWith(bearerPrefix, StringComparison.OrdinalIgnoreCase)
        ? authorization[bearerPrefix.Length..].Trim()
        : null;
}
