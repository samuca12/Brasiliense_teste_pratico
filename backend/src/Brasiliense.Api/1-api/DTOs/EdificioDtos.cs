using System.ComponentModel.DataAnnotations;

namespace Brasiliense.Api.Api.DTOs;

public sealed record EdificioDto(int CodigoEdificio, string NomeEdificio, int Andares, int CodigoCidade);

public sealed class EdificioCreateInput
{
    [Required, StringLength(50, MinimumLength = 1)]
    public string NomeEdificio { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Andares { get; init; }

    [Range(1, int.MaxValue)]
    public int CodigoCidade { get; init; }
}

public sealed class EdificioInput
{
    [Range(1, int.MaxValue)]
    public int CodigoEdificio { get; init; }

    [Required, StringLength(50, MinimumLength = 1)]
    public string NomeEdificio { get; init; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int Andares { get; init; }

    [Range(1, int.MaxValue)]
    public int CodigoCidade { get; init; }
}