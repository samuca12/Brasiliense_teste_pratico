import { FeatureDefinition } from '../../shared/feature-page/feature-definition';

export const cidadeFeature: FeatureDefinition = {
  resource: 'cidades', title: 'Cidades', eyebrow: 'LOCALIZAÇÃO', icon: 'pi-map-marker', recordLabel: 'cidade', recordLabelPlural: 'cidades',
  description: 'Gerencie as cidades vinculadas aos edifícios da carteira.', primaryKey: 'codigoCidade',
  columns: [{ key: 'codigoCidade', label: 'CÓDIGO' }, { key: 'nomeCidade', label: 'CIDADE' }, { key: 'estado', label: 'UF' }],
  fields: [{ key: 'codigoCidade', label: 'Código', type: 'number' }, { key: 'nomeCidade', label: 'Nome da cidade' }, { key: 'estado', label: 'Estado (UF)' }]
};