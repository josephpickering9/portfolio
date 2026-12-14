using Microsoft.EntityFrameworkCore;
using Portfolio.Api.Services;

namespace Portfolio.Api.Tests.Fixtures;

public static class DatabaseCleaner
{
    public static Task TruncateAllTablesAsync(this Database context)
    {
        var tables = context.Model.GetEntityTypes()
            .Select(entityType => entityType.GetTableName())
            .OfType<string>()
            .Distinct()
            .Select(table => $"\"{table}\"");

        // Table names come from the EF model, and TRUNCATE cannot take them as parameters (ExecuteSqlAsync would).
#pragma warning disable EF1002
        return context.Database.ExecuteSqlRawAsync($"TRUNCATE {string.Join(", ", tables)} CASCADE");
#pragma warning restore EF1002
    }
}
