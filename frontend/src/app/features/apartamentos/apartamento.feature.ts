import { FeatureDefinition } from '../../shared/feature-page/feature-definition';

export const apartamentoFeature: FeatureDefinition = {
  resource: 'apartamentos', title: 'Apartamentos', eyebrow: 'UNIDADES', icon: 'pi-th-large', recordLabel: 'apartamento', recordLabelPlural: 'apartamentos',
  description: 'Consulte e mantenha as unidades residenciais por edifício.', primaryKey: 'codigoApartamento',
  columns: [{ key: 'codigoApartamento', label: 'CÓDIGO' }, { key: 'codigoEdificio', label: 'CÓD. EDIFÍCIO' }, { key: 'metragem', label: 'METRAGEM' }, { key: 'andar', label: 'ANDAR' }, { key: 'numeroQuartos', label: 'QUARTOS' }],
  fields: [{ key: 'codigoApartamento', label: 'Código', type: 'number' }, { key: 'codigoEdificio', label: 'Código do edifício', type: 'number' }, { key: 'metragem', label: 'Metragem (m²)', type: 'number', decimal: true }, { key: 'andar', label: 'Andar', type: 'number' }, { key: 'numeroQuartos', label: 'Número de quartos', type: 'number' }]
};