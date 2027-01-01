using System.Data;
using Microsoft.EntityFrameworkCore;

namespace Brasiliense.Api.Data;

public static class DatabaseMigrator
{
    private static readonly string[] ApplicationTables =
    [
        "TABELA_CIDADE",
        "TABELA_EDIFICIO",
        "TABELA_APARTAMENTO",
        "TABELA_PAGAMENTOS_CONDOMINIO"
    ];

    public static async Task<bool> ApplyForDevelopmentAsync(AppDbContext db, CancellationToken cancellationToken = default)
    {
        if (await db.Database.CanConnectAsync(cancellationToken))
        {
            var applicationTableCount = await CountApplicationTablesAsync(db, cancellationToken);
            if (applicationTableCount == ApplicationTables.Length)
            {
                return false;
            }

            if (applicationTableCount != 0)
            {
                throw new InvalidOperationException(
                    "O banco possui parte das tabelas da aplicacao. Nenhuma migration foi executada para preservar o esquema existente.");
            }
        }

        await db.Database.MigrateAsync(cancellationToken);
        return true;
    }

    private static async Task<int> CountApplicationTablesAsync(AppDbContext db, CancellationToken cancellationToken)
    {
        var connection = db.Database.GetDbConnection();
        var openedHere = connection.State != ConnectionState.Open;
        if (openedHere)
        {
            await connection.OpenAsync(cancellationToken);
        }

        try
        {
            await using var check = connection.CreateCommand();
            check.CommandText = """
                SELECT COUNT(*)
                FROM sys.tables AS t
                INNER JOIN sys.schemas AS s ON s.schema_id = t.schema_id
                WHERE s.name = N'dbo'
                  AND t.name IN (N'TABELA_CIDADE', N'TABELA_EDIFICIO', N'TABELA_APARTAMENTO', N'TABELA_PAGAMENTOS_CONDOMINIO');
                """;

            return Convert.ToInt32(await check.ExecuteScalarAsync(cancellationToken));
        }
        finally
        {
            if (openedHere)
            {
                await connection.CloseAsync();
            }
        }
    }
}