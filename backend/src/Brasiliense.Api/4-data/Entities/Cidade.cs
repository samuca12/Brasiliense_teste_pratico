namespace Brasiliense.Api.Data.Entities;

public sealed class Cidade
{
    public int CodigoCidade { get; set; }
    public string NomeCidade { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public ICollection<Edificio> Edificios { get; set; } = new List<Edificio>();
}