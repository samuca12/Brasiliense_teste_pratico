using Brasiliense.Api.Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Brasiliense.Api.Data;

public static class DemoData
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Cidades.AnyAsync()) return;

        db.Cidades.AddRange(
            new Cidade { CodigoCidade = 1, NomeCidade = "Brasília", Estado = "DF" },
            new Cidade { CodigoCidade = 2, NomeCidade = "Goiânia", Estado = "GO" },
            new Cidade { CodigoCidade = 3, NomeCidade = "Anápolis", Estado = "GO" });

        db.Edificios.AddRange(
            new Edificio { CodigoEdificio = 101, NomeEdificio = "Residencial Araucária", Andares = 12, CodigoCidade = 1 },
            new Edificio { CodigoEdificio = 102, NomeEdificio = "Edifício Horizonte", Andares = 16, CodigoCidade = 1 },
            new Edificio { CodigoEdificio = 103, NomeEdificio = "Condomínio Parque Norte", Andares = 9, CodigoCidade = 2 },
            new Edificio { CodigoEdificio = 104, NomeEdificio = "Residencial das Flores", Andares = 8, CodigoCidade = 3 });

        db.Apartamentos.AddRange(
            new Apartamento { CodigoApartamento = 1001, CodigoEdificio = 101, Metragem = 74.50m, Andar = 2, NumeroQuartos = 2 },
            new Apartamento { CodigoApartamento = 1002, CodigoEdificio = 101, Metragem = 91.00m, Andar = 5, NumeroQuartos = 3 },
            new Apartamento { CodigoApartamento = 1003, CodigoEdificio = 102, Metragem = 68.25m, Andar = 3, NumeroQuartos = 2 },
            new Apartamento { CodigoApartamento = 1004, CodigoEdificio = 102, Metragem = 108.00m, Andar = 11, NumeroQuartos = 3 },
            new Apartamento { CodigoApartamento = 1005, CodigoEdificio = 103, Metragem = 82.40m, Andar = 6, NumeroQuartos = 2 },
            new Apartamento { CodigoApartamento = 1006, CodigoEdificio = 104, Metragem = 59.90m, Andar = 1, NumeroQuartos = 1 });

        db.Pagamentos.AddRange(
            new PagamentoCondominio { CodigoPagamento = 3001, CodigoApartamento = 1001, DataPagamento = new DateTime(2026, 1, 5), ValorPagamento = 540.00m },
            new PagamentoCondominio { CodigoPagamento = 3002, CodigoApartamento = 1002, DataPagamento = new DateTime(2026, 1, 8), ValorPagamento = 680.50m },
            new PagamentoCondominio { CodigoPagamento = 3003, CodigoApartamento = 1003, DataPagamento = new DateTime(2026, 1, 10), ValorPagamento = 495.00m },
            new PagamentoCondominio { CodigoPagamento = 3004, CodigoApartamento = 1004, DataPagamento = new DateTime(2026, 1, 12), ValorPagamento = 720.00m },
            new PagamentoCondominio { CodigoPagamento = 3005, CodigoApartamento = 1005, DataPagamento = new DateTime(2026, 1, 15), ValorPagamento = 610.25m },
            new PagamentoCondominio { CodigoPagamento = 3006, CodigoApartamento = 1006, DataPagamento = new DateTime(2026, 1, 18), ValorPagamento = 430.00m },
            new PagamentoCondominio { CodigoPagamento = 3007, CodigoApartamento = 1001, DataPagamento = new DateTime(2026, 2, 5), ValorPagamento = 540.00m },
            new PagamentoCondominio { CodigoPagamento = 3008, CodigoApartamento = 1003, DataPagamento = new DateTime(2026, 2, 10), ValorPagamento = 495.00m });

        await db.SaveChangesAsync();
    }

}