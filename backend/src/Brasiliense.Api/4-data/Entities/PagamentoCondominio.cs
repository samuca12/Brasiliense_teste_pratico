namespace Brasiliense.Api.Data.Entities;

public sealed class PagamentoCondominio
{
    public int CodigoPagamento { get; set; }
    public int CodigoApartamento { get; set; }
    public DateTime DataPagamento { get; set; }
    public decimal ValorPagamento { get; set; }
    public Apartamento? Apartamento { get; set; }
}