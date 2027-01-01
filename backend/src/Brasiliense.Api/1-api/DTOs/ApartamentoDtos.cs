using System.ComponentModel.DataAnnotations;

namespace Brasiliense.Api.Api.DTOs;

public sealed record ApartamentoDto(int CodigoApartamento, int CodigoEdificio, decimal Metragem, int Andar, int NumeroQuartos);

public sealed class ApartamentoInput
{
    [Range(1, int.MaxValue)]
    public int CodigoApartamento { get; init; }

    [Range(1, int.MaxValue)]
    public int CodigoEdificio { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal Metragem { get; init; }

    [Range(0, int.MaxValue)]
    public int Andar { get; init; }

    [Range(0, int.MaxValue)]
    public int NumeroQuartos { get; init; }
}

public sealed class ApartamentoChildInput
{
    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal Metragem { get; init; }

    [Range(0, int.MaxValue)]
    public int Andar { get; init; }

    [Range(0, int.MaxValue)]
    public int NumeroQuartos { get; init; }
}