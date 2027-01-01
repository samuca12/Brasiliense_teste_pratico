using System.ComponentModel.DataAnnotations;

namespace Brasiliense.Api.Api.DTOs;

public sealed record PagamentoDto(int CodigoPagamento, int CodigoApartamento, DateTime DataPagamento, decimal ValorPagamento);

public sealed class PagamentoInput
{
    [Range(1, int.MaxValue)]
    public int CodigoPagamento { get; init; }

    [Range(1, int.MaxValue)]
    public int CodigoApartamento { get; init; }

    [Required]
    [Range(typeof(DateTime), "1753-01-01T00:00:00", "9999-12-31T23:59:59.997", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public DateTime? DataPagamento { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal ValorPagamento { get; init; }
}

public sealed class PagamentoChildInput
{
    [Required]
    [Range(typeof(DateTime), "1753-01-01T00:00:00", "9999-12-31T23:59:59.997", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public DateTime? DataPagamento { get; init; }

    [Range(typeof(decimal), "0.01", "9999999999999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal ValorPagamento { get; init; }
}