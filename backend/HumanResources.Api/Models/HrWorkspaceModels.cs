namespace HumanResources.Api.Models;

public sealed record HrDataSourceStatus(
    string ConnectionStringName,
    bool IsConfigured,
    string Provider,
    string Notes);

public sealed record LeaveRequestSummary(
    Guid Id,
    string EmployeeName,
    string Department,
    string LeaveType,
    DateOnly StartDate,
    DateOnly EndDate,
    int TotalDays,
    string Status);

public sealed record OvertimeRequestSummary(
    Guid Id,
    string EmployeeName,
    string Department,
    DateOnly WorkDate,
    decimal Hours,
    string Reason,
    string Status);

public sealed record VisaDocumentRequestSummary(
    Guid Id,
    string EmployeeName,
    string Country,
    string Purpose,
    DateOnly RequestedAt,
    string Status);

public sealed record PaymentRequestSummary(
    Guid Id,
    string Requester,
    string Category,
    decimal Amount,
    string Currency,
    DateOnly DueDate,
    string Status);

public sealed record BirthdaySummary(
    string EmployeeName,
    string Department,
    DateOnly BirthDate,
    int DaysUntil);

public sealed record EmployeeDistributionSummary(
    string Department,
    int EmployeeCount,
    decimal Percentage);

public sealed record OfficialHolidaySummary(
    string Name,
    DateOnly Date,
    string Region,
    decimal DurationDays);

public sealed record LeaveInfoSummary(
    string EmployeeName,
    int AnnualEntitlementDays,
    int UsedDays,
    int PendingDays,
    int RemainingDays);
