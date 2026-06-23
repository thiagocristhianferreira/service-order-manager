using Microsoft.EntityFrameworkCore;
using ServiceOrderManager.Infrastructure.Persistence;

namespace ServiceOrderManager.Api.Common;

public static class MigrationExtensions
{
    /// <summary>
    /// Aplica as migrations pendentes na inicialização. Prático para o
    /// docker-compose: ao subir, o banco já fica com as tabelas criadas
    /// sem precisar rodar 'dotnet ef database update' na mão.
    /// </summary>
    public static async Task ApplyMigrationsAsync(this WebApplication app)
    {
        await using var scope = app.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        await context.Database.MigrateAsync();
    }
}
