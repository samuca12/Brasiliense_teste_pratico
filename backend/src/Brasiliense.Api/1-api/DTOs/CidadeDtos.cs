using System.ComponentModel.DataAnnotations;

namespace Brasiliense.Api.Api.DTOs;

public sealed record CidadeDto(int CodigoCidade, string NomeCidade, string Estado);

public sealed class CidadeInput
{
    [Range(1, int.MaxValue)]
    public int CodigoCidade { get; init; }

    [Required, StringLength(50, MinimumLength = 1)]
    public string NomeCidade { get; init; } = string.Empty;

    [Required, StringLength(2, MinimumLength = 2), RegularExpression("^[A-Za-z]{2}$")]
    public string Estado { get; init; } = string.Empty;
}