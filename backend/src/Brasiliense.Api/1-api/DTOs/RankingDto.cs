namespace Brasiliense.Api.Api.DTOs;

public sealed record RankingCondominioDto(
	int CodigoApartamento,
	int CodigoEdificio,
	string NomeEdificio,
	decimal Metragem,
	int Andar,
	int NumeroQuartos,
	string NomeCidade,
	string Estado,
	decimal TotalPago);