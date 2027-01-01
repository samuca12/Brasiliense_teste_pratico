import { FeatureDefinition } from '../../shared/feature-page/feature-definition';

export const edificioFeature: FeatureDefinition = {
  resource: 'edificios', title: 'Edifícios', eyebrow: 'CARTEIRA PREDIAL', icon: 'pi-building', recordLabel: 'edifício', recordLabelPlural: 'edifícios',
  description: 'Cadastre e mantenha os edifícios e seus dados de localização.', primaryKey: 'codigoEdificio',
  columns: [{ key: 'codigoEdificio', label: 'CÓDIGO' }, { key: 'nomeEdificio', label: 'EDIFÍCIO' }, { key: 'andares', label: 'ANDARES' }, { key: 'codigoCidade', label: 'CÓD. CIDADE' }],
  fields: [{ key: 'codigoEdificio', label: 'Código', type: 'number' }, { key: 'nomeEdificio', label: 'Nome do edifício' }, { key: 'andares', label: 'Quantidade de andares', type: 'number' }, { key: 'codigoCidade', label: 'Código da cidade', type: 'number' }]
};