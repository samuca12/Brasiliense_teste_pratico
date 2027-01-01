namespace Brasiliense.Api.Data.Entities;

public sealed class Edificio
{
    public int CodigoEdificio { get; set; }
    public string NomeEdificio { get; set; } = string.Empty;
    public int Andares { get; set; }
    public int CodigoCidade { get; set; }
    public Cidade? Cidade { get; set; }
    public ICollection<Apartamento> Apartamentos { get; set; } = new List<Apartamento>();
}