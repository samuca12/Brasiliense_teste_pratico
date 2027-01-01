import { FeatureDefinition } from '../../shared/feature-page/feature-definition';

export const pagamentoFeature: FeatureDefinition = {
  resource: 'pagamentos', title: 'Pagamentos', eyebrow: 'FINANCEIRO', icon: 'pi-wallet', recordLabel: 'pagamento', recordLabelPlural: 'pagamentos',
  description: 'Acompanhe os pagamentos de condomínio registrados por unidade.', primaryKey: 'codigoPagamento',
  columns: [{ key: 'codigoPagamento', label: 'CÓDIGO' }, { key: 'codigoApartamento', label: 'CÓD. APARTAMENTO' }, { key: 'dataPagamento', label: 'DATA' }, { key: 'valorPagamento', label: 'VALOR' }],
  fields: [{ key: 'codigoPagamento', label: 'Código', type: 'number' }, { key: 'codigoApartamento', label: 'Código do apartamento', type: 'number' }, { key: 'dataPagamento', label: 'Data do pagamento', type: 'date' }, { key: 'valorPagamento', label: 'Valor pago (R$)', type: 'number', decimal: true }]
};