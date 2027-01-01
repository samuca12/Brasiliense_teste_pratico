namespace Brasiliense.Api.Data.Entities;

public sealed class Apartamento
{
    public int CodigoApartamento { get; set; }
    public int CodigoEdificio { get; set; }
    public decimal Metragem { get; set; }
    public int Andar { get; set; }
    public int NumeroQuartos { get; set; }
    public Edificio? Edificio { get; set; }
    public ICollection<PagamentoCondominio> Pagamentos { get; set; } = new List<PagamentoCondominio>();
}