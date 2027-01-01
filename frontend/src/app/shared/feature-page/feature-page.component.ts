import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, DestroyRef, inject } from '@angular/core';
import { FormControl, FormGroup, FormRecord, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TableModule } from 'primeng/table';
import { ApiEntity, ApiInput } from '../../core/models/api.models';
import { ApiResourceService } from '../../core/services/api-resource.service';
import { edificioFeature } from '../../features/edificios/edificio.feature';
import { FeatureDefinition, FieldDefinition } from './feature-definition';

@Component({
  selector: 'app-feature-page',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ButtonModule, ConfirmDialogModule, DialogModule, InputTextModule, TableModule],
  providers: [ConfirmationService],
  template: `
    <div class="page-heading">
      <div class="page-identity">
        <div class="page-mark" aria-hidden="true"><i [class]="'pi ' + definition.icon"></i></div>
        <div class="heading-copy">
          <div class="eyebrow">{{ definition.eyebrow }}</div>
          <h1>{{ definition.title }}</h1>
          <p>{{ definition.description }}</p>
        </div>
      </div>
      @if (!definition.readOnly) {
        <p-button label="Novo registro" icon="pi pi-plus" (onClick)="openCreate()" />
      } @else {
        <p-button label="Atualizar ranking" icon="pi pi-refresh" [outlined]="true" (onClick)="load()" />
      }
    </div>

    @if (definition.periodFilter) {
      <form [formGroup]="periodForm" (ngSubmit)="load()" class="period-filter">
        <label><span>De</span><input pInputText type="date" formControlName="dt_inicio" /></label>
        <label><span>Até</span><input pInputText type="date" formControlName="dt_termino" /></label>
        <p-button label="Aplicar período" icon="pi pi-filter" type="submit" [disabled]="periodForm.invalid" />
      </form>
      @if (periodForm.errors?.['invalidRange']) {
        <p class="period-error" role="alert">A data inicial precisa ser anterior ou igual à data final.</p>
      }
    }

    <section class="table-section" aria-label="Registros">
      <div class="table-toolbar">
        <div class="record-count"><span class="count-mark"></span><strong>{{ rows.length }}</strong><span>{{ rows.length === 1 ? definition.recordLabel : definition.recordLabelPlural }}</span></div>
      </div>
      <p-table [value]="rows" [loading]="loading" [paginator]="true" [rows]="10" [rowsPerPageOptions]="[10, 25, 50]" [showCurrentPageReport]="true" currentPageReportTemplate="{first}–{last} de {totalRecords}" [tableStyle]="{ 'min-width': '38rem' }" styleClass="records-table">
        <ng-template #header>
          <tr>
            @for (column of definition.columns; track column.key) { <th>{{ column.label }}</th> }
            @if (!definition.readOnly) { <th class="actions-heading">AÇÕES</th> }
          </tr>
        </ng-template>
        <ng-template #body let-row>
          <tr>
            @for (column of definition.columns; track column.key) {
              <td [class.key-cell]="column.key === definition.primaryKey">{{ formatCell(row[column.key], column) }}</td>
            }
            @if (!definition.readOnly) {
              <td class="row-actions">
                <p-button icon="pi pi-pencil" [text]="true" [rounded]="true" severity="secondary" ariaLabel="Editar registro" (onClick)="openEdit(row)" />
                <p-button icon="pi pi-trash" [text]="true" [rounded]="true" severity="danger" ariaLabel="Excluir registro" (onClick)="confirmDelete(row)" />
              </td>
            }
          </tr>
        </ng-template>
        <ng-template #emptymessage>
          <tr><td [attr.colspan]="definition.columns.length + (definition.readOnly ? 0 : 1)"><div class="empty-state"><i class="pi pi-inbox"></i><strong>Nenhum registro encontrado</strong><span>Os dados serão exibidos aqui quando estiverem disponíveis na API.</span></div></td></tr>
        </ng-template>
      </p-table>
    </section>

    <p-dialog [header]="editingId === null ? 'Novo registro' : 'Editar registro'" [visible]="dialogVisible" (visibleChange)="dialogVisible = $event" [modal]="true" [draggable]="false" [resizable]="false" [style]="{ width: 'min(540px, 94vw)' }">
      @if (dialogVisible) {
      <form [formGroup]="form" (ngSubmit)="save()" class="record-form">
        @for (field of definition.fields; track field.key) {
          <label class="form-field" [for]="field.key">
            <span>{{ field.label }} <span aria-hidden="true">*</span></span>
            <input pInputText required [id]="field.key" [type]="field.type || 'text'" [attr.step]="field.type === 'number' ? (field.decimal ? '0.01' : '1') : null" [formControlName]="field.key" />
          </label>
        }
        <div class="form-actions">
          <p-button label="Cancelar" severity="secondary" [text]="true" type="button" (onClick)="dialogVisible = false" />
          <p-button label="Salvar registro" icon="pi pi-check" type="submit" [disabled]="form.invalid || saving" [loading]="saving" />
        </div>
      </form>
      }
    </p-dialog>
    <p-confirmdialog />
  `,
  styleUrl: './feature-page.component.scss'
})
export class FeaturePageComponent {
  private readonly route = inject(ActivatedRoute);
  private readonly api = inject(ApiResourceService);
  private readonly confirmation = inject(ConfirmationService);
  private readonly messages = inject(MessageService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly changeDetector = inject(ChangeDetectorRef);

  definition = edificioFeature;
  rows: Array<Record<string, unknown>> = [];
  form = new FormRecord<FormControl<unknown>>({});
  periodForm = new FormGroup({
    dt_inicio: new FormControl(this.firstDayOfYear(), { nonNullable: true, validators: Validators.required }),
    dt_termino: new FormControl(this.today(), { nonNullable: true, validators: Validators.required })
  });
  loading = false;
  saving = false;
  dialogVisible = false;
  editingId: number | null = null;

  constructor() {
    this.route.data.pipe(takeUntilDestroyed(this.destroyRef)).subscribe(data => {
      this.definition = data['feature'] as FeatureDefinition ?? edificioFeature;
      this.load();
    });
  }

  load(): void {
    const periodValues = this.periodForm.getRawValue();
    const period = this.definition.periodFilter
      ? { dt_inicio: periodValues.dt_inicio, dt_termino: periodValues.dt_termino }
      : undefined;
    if (period && period.dt_inicio > period.dt_termino) {
      this.periodForm.setErrors({ invalidRange: true });
      this.rows = [];
      return;
    }

    this.periodForm.setErrors(null);
    this.loading = true;
    this.api.list(this.definition.resource, period).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: items => { this.rows = items.map(item => item as unknown as Record<string, unknown>); this.loading = false; this.changeDetector.markForCheck(); },
      error: () => { this.rows = []; this.loading = false; this.changeDetector.markForCheck(); }
    });
  }

  openCreate(): void {
    this.editingId = null;
    this.buildForm();
    this.dialogVisible = true;
  }

  openEdit(row: Record<string, unknown>): void {
    this.editingId = Number(row[this.definition.primaryKey]);
    this.buildForm(row);
    this.dialogVisible = true;
  }

  save(): void {
    if (this.form.invalid || this.saving) return;
    const payload = this.form.getRawValue();
    for (const field of this.definition.fields) {
      if (field.type === 'number' && payload[field.key] !== null && payload[field.key] !== '') payload[field.key] = Number(payload[field.key]);
      if (field.type === 'date' && payload[field.key]) payload[field.key] = `${payload[field.key]}T00:00:00`;
    }
    this.saving = true;
    const saved = () => {
      this.saving = false;
      this.dialogVisible = false;
      this.messages.add({ severity: 'success', summary: 'Registro salvo', detail: 'Os dados foram atualizados com sucesso.', life: 3000 });
      this.load();
    };
    const failed = () => { this.saving = false; };
    if (this.editingId === null) {
      this.api.create(this.definition.resource, payload as ApiInput).subscribe({ next: saved, error: failed });
    } else {
      this.api.update(this.definition.resource, this.editingId, payload as ApiInput).subscribe({ next: saved, error: failed });
    }
  }

  confirmDelete(row: Record<string, unknown>): void {
    const id = Number(row[this.definition.primaryKey]);
    this.confirmation.confirm({
      header: 'Excluir registro',
      message: `Deseja excluir o registro ${id}? Esta ação não pode ser desfeita.`,
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Excluir',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => this.api.delete(this.definition.resource, id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => { this.messages.add({ severity: 'success', summary: 'Registro excluído', life: 2500 }); this.load(); }
      })
    });
  }

  formatCell(value: unknown, field: FieldDefinition): string {
    if (value === null || value === undefined || value === '') return '—';
    if (field.key === 'dataPagamento') return new Intl.DateTimeFormat('pt-BR', { dateStyle: 'medium' }).format(new Date(String(value)));
    if (field.key === 'valorPagamento' || field.key === 'totalPago' || field.key === 'metragem') {
      const formatted = new Intl.NumberFormat('pt-BR', { minimumFractionDigits: 2, maximumFractionDigits: 2 }).format(Number(value));
      return field.key === 'metragem' ? `${formatted} m²` : `R$ ${formatted}`;
    }
    return String(value);
  }

  private buildForm(row?: Record<string, unknown>): void {
    this.form = new FormRecord<FormControl<unknown>>({});
    for (const field of this.definition.fields) {
      let value = row?.[field.key] ?? (field.type === 'number' ? null : '');
      if (field.type === 'date' && value) value = String(value).slice(0, 10);
      const control = new FormControl<unknown>(value, Validators.required);
      if (row && field.key === this.definition.primaryKey) control.disable();
      this.form.addControl(field.key, control);
    }
  }

  private today(): string {
    const now = new Date();
    const month = String(now.getMonth() + 1).padStart(2, '0');
    const day = String(now.getDate()).padStart(2, '0');
    return `${now.getFullYear()}-${month}-${day}`;
  }

  private firstDayOfYear(): string {
    return `${new Date().getFullYear()}-01-01`;
  }
}