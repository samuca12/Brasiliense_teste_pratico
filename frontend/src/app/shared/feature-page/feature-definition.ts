import { ResourceKey } from '../../core/models/api.models';

export interface FieldDefinition {
  key: string;
  label: string;
  type?: 'text' | 'number' | 'date';
  decimal?: boolean;
}

export interface FeatureDefinition {
  resource: ResourceKey;
  title: string;
  eyebrow: string;
  icon: string;
  recordLabel: string;
  recordLabelPlural: string;
  description: string;
  primaryKey: string;
  columns: FieldDefinition[];
  fields: FieldDefinition[];
  readOnly?: boolean;
  periodFilter?: boolean;
}