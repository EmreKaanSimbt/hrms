using System.Text.Json;
using HumanResources.Api.Models;

namespace HumanResources.Api.Services;

public sealed class UserStore
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        WriteIndented = true
    };

    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly string _filePath;
    private readonly PasswordHasher _passwordHasher;

    public UserStore(IHostEnvironment environment, PasswordHasher passwordHasher)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "App_Data", "users.json");
        _passwordHasher = passwordHasher;
    }

    public async Task EnsureSeedUserAsync()
    {
        await _gate.WaitAsync();

        try
        {
            var users = await LoadUnlockedAsync();

            if (users.Count > 0)
            {
                return;
            }

            users.Add(new UserRecord
            {
                Email = "admin@hr.local",
                FullName = "HR Administrator",
                Role = "Administrator",
                PasswordHash = _passwordHasher.HashPassword("Admin123!")
            });

            await SaveUnlockedAsync(users);
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<UserRecord?> FindByEmailAsync(string email)
    {
        await _gate.WaitAsync();

        try
        {
            var users = await LoadUnlockedAsync();

            return users.FirstOrDefault(user =>
                string.Equals(user.Email, email.Trim(), StringComparison.OrdinalIgnoreCase));
        }
        finally
        {
            _gate.Release();
        }
    }

    public async Task<UserRecord?> FindByIdAsync(Guid id)
    {
        await _gate.WaitAsync();

        try
        {
            var users = await LoadUnlockedAsync();
            return users.FirstOrDefault(user => user.Id == id);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<List<UserRecord>> LoadUnlockedAsync()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        await using var stream = File.OpenRead(_filePath);
        return await JsonSerializer.DeserializeAsync<List<UserRecord>>(stream, JsonOptions) ?? [];
    }

    private async Task SaveUnlockedAsync(List<UserRecord> users)
    {
        var directory = Path.GetDirectoryName(_filePath);

        if (!string.IsNullOrWhiteSpace(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await using var stream = File.Create(_filePath);
        await JsonSerializer.SerializeAsync(stream, users, JsonOptions);
    }
}

