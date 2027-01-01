export interface CidadeDto {
  codigoCidade: number;
  nomeCidade: string;
  estado: string;
}

export interface EdificioDto {
  codigoEdificio: number;
  nomeEdificio: string;
  andares: number;
  codigoCidade: number;
}

export interface ApartamentoDto {
  codigoApartamento: number;
  codigoEdificio: number;
  metragem: number;
  andar: number;
  numeroQuartos: number;
}

export interface PagamentoDto {
  codigoPagamento: number;
  codigoApartamento: number;
  dataPagamento: string;
  valorPagamento: number;
}

export interface RankingCondominioDto {
  codigoApartamento: number;
  codigoEdificio: number;
  nomeEdificio: string;
  metragem: number;
  andar: number;
  numeroQuartos: number;
  nomeCidade: string;
  estado: string;
  totalPago: number;
}

export type ApiEntity = CidadeDto | EdificioDto | ApartamentoDto | PagamentoDto | RankingCondominioDto;
export type ApiInput = Partial<CidadeDto & EdificioDto & ApartamentoDto & PagamentoDto>;
export type ResourceKey = 'cidades' | 'edificios' | 'apartamentos' | 'pagamentos' | 'ranking';