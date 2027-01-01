import { FeatureDefinition } from '../../shared/feature-page/feature-definition';

export const rankingFeature: FeatureDefinition = {
  resource: 'ranking', title: 'Ranking de apartamentos', eyebrow: 'ANÁLISE', icon: 'pi-chart-bar', recordLabel: 'apartamento ranqueado', recordLabelPlural: 'apartamentos ranqueados',
  description: 'Os três maiores totais pagos por apartamento no período selecionado.', primaryKey: 'codigoApartamento',
  columns: [
    { key: 'codigoApartamento', label: 'APARTAMENTO' }, { key: 'nomeEdificio', label: 'EDIFÍCIO' },
    { key: 'nomeCidade', label: 'CIDADE' }, { key: 'metragem', label: 'METRAGEM' },
    { key: 'andar', label: 'ANDAR' }, { key: 'numeroQuartos', label: 'QUARTOS' },
    { key: 'totalPago', label: 'TOTAL PAGO' }
  ],
  fields: [], readOnly: true, periodFilter: true
};