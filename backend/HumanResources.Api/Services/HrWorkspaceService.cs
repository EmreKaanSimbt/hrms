using HumanResources.Api.Models;

namespace HumanResources.Api.Services;

public sealed class HrWorkspaceService
{
    private const string PostgreSqlConnectionStringName = "PostgreSql";
    private readonly IConfiguration configuration;

    public HrWorkspaceService(IConfiguration configuration)
    {
        this.configuration = configuration;
    }

    public HrDataSourceStatus GetDataSourceStatus()
    {
        var connectionString = configuration.GetConnectionString(PostgreSqlConnectionStringName);
        var isConfigured = !string.IsNullOrWhiteSpace(connectionString)
            && !connectionString.Contains("change-me", StringComparison.OrdinalIgnoreCase);

        return new HrDataSourceStatus(
            PostgreSqlConnectionStringName,
            isConfigured,
            "PostgreSQL",
            isConfigured
                ? "PostgreSQL connection string is configured. Replace placeholder methods with repository queries."
                : "Placeholder data is active. Configure ConnectionStrings:PostgreSql for a real database.");
    }

    public IReadOnlyCollection<LeaveRequestSummary> GetLeaveRequests() =>
    [
        new(
            Guid.Parse("ef2d7f1b-6b52-40d1-8edc-cb4491d7f31f"),
            "Aylin Demir",
            "People Operations",
            "Yillik izin",
            new DateOnly(2026, 6, 3),
            new DateOnly(2026, 6, 7),
            5,
            "Pending"),
        new(
            Guid.Parse("f106822a-7066-48fc-b50f-61c379bd49ec"),
            "Can Yildiz",
            "Operations",
            "Mazeret izni",
            new DateOnly(2026, 5, 21),
            new DateOnly(2026, 5, 21),
            1,
            "Approved"),
        new(
            Guid.Parse("d7b1b6c6-920f-4b16-84a2-2f62a2334ad5"),
            "Selin Arslan",
            "Finance",
            "Hastalik izni",
            new DateOnly(2026, 5, 13),
            new DateOnly(2026, 5, 15),
            3,
            "Completed")
    ];

    public IReadOnlyCollection<OvertimeRequestSummary> GetOvertimeRequests() =>
    [
        new(
            Guid.Parse("be2fb433-8f2e-4fa5-82eb-98002905e3e7"),
            "Mert Kaya",
            "Engineering",
            new DateOnly(2026, 5, 18),
            3.5m,
            "Release support",
            "Pending"),
        new(
            Guid.Parse("c82a85c4-1e95-44b5-97f4-7694956128af"),
            "Can Yildiz",
            "Operations",
            new DateOnly(2026, 5, 20),
            2m,
            "Facility inspection",
            "Approved")
    ];

    public IReadOnlyCollection<VisaDocumentRequestSummary> GetVisaDocumentRequests() =>
    [
        new(
            Guid.Parse("1f050247-1154-4f07-8f7f-f3cfef7be59e"),
            "Aylin Demir",
            "Germany",
            "Conference invitation letter",
            new DateOnly(2026, 5, 12),
            "In preparation"),
        new(
            Guid.Parse("266ac405-891d-4787-a10b-772b945bf91d"),
            "Mert Kaya",
            "Netherlands",
            "Customer workshop travel",
            new DateOnly(2026, 5, 10),
            "Ready")
    ];

    public IReadOnlyCollection<PaymentRequestSummary> GetPaymentRequests() =>
    [
        new(
            Guid.Parse("f8bf4ca8-f4f6-419e-a24f-25c32e568971"),
            "Selin Arslan",
            "Training reimbursement",
            12500m,
            "TRY",
            new DateOnly(2026, 5, 24),
            "Pending finance review"),
        new(
            Guid.Parse("24e5c8bb-282d-422d-9e3b-3ea136a781ee"),
            "Can Yildiz",
            "Travel advance",
            8600m,
            "TRY",
            new DateOnly(2026, 5, 29),
            "Approved")
    ];

    public IReadOnlyCollection<BirthdaySummary> GetUpcomingBirthdays() =>
    [
        new("Aylin Demir", "People Operations", new DateOnly(2026, 5, 18), 3),
        new("Mert Kaya", "Engineering", new DateOnly(2026, 5, 23), 8),
        new("Selin Arslan", "Finance", new DateOnly(2026, 6, 2), 18)
    ];

    public IReadOnlyCollection<EmployeeDistributionSummary> GetEmployeeDistribution() =>
    [
        new("Engineering", 18, 36m),
        new("People Operations", 8, 16m),
        new("Finance", 10, 20m),
        new("Operations", 14, 28m)
    ];

    public IReadOnlyCollection<OfficialHolidaySummary> GetOfficialHolidays() =>
    [
        new("Ataturk'u Anma, Genclik ve Spor Bayrami", new DateOnly(2026, 5, 19), "Turkiye", 1m),
        new("Kurban Bayrami Arifesi", new DateOnly(2026, 5, 26), "Turkiye", 0.5m),
        new("Kurban Bayrami", new DateOnly(2026, 5, 27), "Turkiye", 4m),
        new("Demokrasi ve Milli Birlik Gunu", new DateOnly(2026, 7, 15), "Turkiye", 1m)
    ];

    public IReadOnlyCollection<LeaveInfoSummary> GetLeaveInfo() =>
    [
        new("Aylin Demir", 20, 6, 5, 9),
        new("Mert Kaya", 18, 4, 0, 14),
        new("Selin Arslan", 20, 12, 0, 8),
        new("Can Yildiz", 16, 3, 1, 12)
    ];
}
