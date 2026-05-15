namespace HumanResources.Api.Models;

public sealed record LoginRequest(string Email, string Password);

public sealed record LoginResponse(string Token, DateTimeOffset ExpiresAt, UserProfile User);

public sealed record ErrorResponse(string Message);

public sealed record UserProfile(Guid Id, string Email, string FullName, string Role)
{
    public static UserProfile From(UserRecord user) =>
        new(user.Id, user.Email, user.FullName, user.Role);
}

public sealed record EmployeeSummary(
    int EmployeeNumber,
    string FullName,
    string Department,
    string Title,
    string Status);

