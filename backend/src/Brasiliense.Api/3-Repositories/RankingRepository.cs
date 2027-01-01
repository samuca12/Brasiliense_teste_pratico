using System.Data;
using Brasiliense.Api.Api.DTOs;
using Dapper;
using Microsoft.Data.SqlClient;

namespace Brasiliense.Api.Repositories;

public sealed class RankingRepository(IConfiguration configuration) : IRankingRepository
{
    public sealed class RankingCondominioRow
    {
        public int CodigoApartamento { get; set; }
        public int CodigoEdificio { get; set; }
        public string NomeEdificio { get; set; } = string.Empty;
        public decimal Metragem { get; set; }
        public int Andar { get; set; }
        public int NumeroQuartos { get; set; }
        public string NomeCidade { get; set; } = string.Empty;
        public string Estado { get; set; } = string.Empty;
        public decimal TotalPago { get; set; }
    }

    public async Task<IReadOnlyList<RankingCondominioDto>> ObterAsync(DateTime dataInicio, DateTime dataTermino, CancellationToken cancellationToken)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection");
        var procedure = configuration["Ranking:StoredProcedure"] ?? "dbo.sp_ranking_condominio";
        if (string.IsNullOrWhiteSpace(connectionString) || string.IsNullOrWhiteSpace(procedure))
        {
            throw new InvalidOperationException("Configure ConnectionStrings:DefaultConnection e Ranking:StoredProcedure no backend.");
        }

        await using var connection = new SqlConnection(connectionString);
        var parameters = new { dt_inicio = dataInicio, dt_termino = dataTermino };
        var command = new CommandDefinition(procedure, parameters, commandType: CommandType.StoredProcedure, cancellationToken: cancellationToken);
        var rows = await connection.QueryAsync<RankingCondominioRow>(command);
        return rows.Select(row => new RankingCondominioDto(
            row.CodigoApartamento,
            row.CodigoEdificio,
            row.NomeEdificio,
            row.Metragem,
            row.Andar,
            row.NumeroQuartos,
            row.NomeCidade,
            row.Estado,
            row.TotalPago)).AsList();
    }
}
