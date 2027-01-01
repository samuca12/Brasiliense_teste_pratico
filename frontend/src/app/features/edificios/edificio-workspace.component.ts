import { CommonModule } from '@angular/common';
import { ChangeDetectorRef, Component, DestroyRef, inject } from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ConfirmationService, MessageService } from 'primeng/api';
import { ButtonModule } from 'primeng/button';
import { ConfirmDialogModule } from 'primeng/confirmdialog';
import { DialogModule } from 'primeng/dialog';
import { InputTextModule } from 'primeng/inputtext';
import { TableModule } from 'primeng/table';
import { Observable } from 'rxjs';
import { ApartamentoDto, ApiInput, CidadeDto, EdificioDto, PagamentoDto } from '../../core/models/api.models';
import { ApiResourceService } from '../../core/services/api-resource.service';

type DialogMode = 'edificio' | 'apartamento' | 'pagamento';

@Component({
  selector: 'app-edificio-workspace',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, ButtonModule, ConfirmDialogModule, DialogModule, InputTextModule, TableModule],
  providers: [ConfirmationService],
  template: `
    <header class="workspace-heading">
      <div class="workspace-mark" aria-hidden="true"><i class="pi pi-building"></i></div>
      <div class="workspace-title">
        <div class="eyebrow">GESTÃO PREDIAL</div>
        <h1>Edifícios</h1>
        <p>Selecione um edifício para administrar suas unidades e pagamentos.</p>
      </div>
      <p-button label="Novo edifício" icon="pi pi-plus" (onClick)="openCreateBuilding()" />
    </header>

    <section class="workspace-section buildings-section" aria-labelledby="buildings-title">
      <header class="section-heading">
        <div class="section-number">01</div>
        <div><h2 id="buildings-title">Edifícios</h2><p>{{ buildings.length }} {{ buildings.length === 1 ? 'edifício cadastrado' : 'edifícios cadastrados' }}</p></div>
      </header>
      <p-table [value]="buildings" [loading]="loadingBuildings" styleClass="workspace-table buildings-table">
        <ng-template #header><tr><th>CÓDIGO</th><th>EDIFÍCIO</th><th>CIDADE</th><th>ANDARES</th><th class="action-column">AÇÕES</th></tr></ng-template>
        <ng-template #body let-building>
          <tr class="selectable-row" [class.selected-row]="selectedBuilding?.codigoEdificio === building.codigoEdificio" tabindex="0" (click)="selectBuilding(building)" (keydown.enter)="selectBuilding(building)">
            <td class="key-cell">{{ building.codigoEdificio }}</td>
            <td class="building-name">{{ building.nomeEdificio }}</td>
            <td>{{ cityName(building.codigoCidade) }}</td>
            <td>{{ building.andares }}</td>
            <td class="row-actions">
                <p-button icon="pi pi-pencil" [text]="true" [rounded]="true" severity="secondary" ariaLabel="Editar edifício" (onClick)="$event.stopPropagation(); openEditBuilding(building)" />
                <p-button icon="pi pi-trash" [text]="true" [rounded]="true" severity="danger" ariaLabel="Excluir edifício" (onClick)="$event.stopPropagation(); confirmDeleteBuilding(building)" />
            </td>
          </tr>
        </ng-template>
        <ng-template #emptymessage><tr><td colspan="5"><div class="empty-state">Nenhum edifício cadastrado.</div></td></tr></ng-template>
      </p-table>
    </section>

    @if (selectedBuilding) {
      <div class="detail-grid">
      <section class="workspace-section detail-section" aria-labelledby="apartments-title">
        <header class="section-heading detail-heading">
          <div class="section-number">02</div>
          <div><h2 id="apartments-title">Apartamentos</h2><p>Unidades de <strong>{{ selectedBuilding.nomeEdificio }}</strong></p></div>
          <p-button label="Novo apartamento" icon="pi pi-plus" [outlined]="true" (onClick)="openCreateApartment()" />
        </header>
        <p-table [value]="apartments" [loading]="loadingApartments" styleClass="workspace-table apartments-table">
          <ng-template #header><tr><th>CÓDIGO</th><th>METRAGEM</th><th>ANDAR</th><th>QUARTOS</th><th class="action-column">AÇÕES</th></tr></ng-template>
          <ng-template #body let-apartment>
            <tr class="selectable-row" [class.selected-row]="selectedApartment?.codigoApartamento === apartment.codigoApartamento" tabindex="0" (click)="selectApartment(apartment)" (keydown.enter)="selectApartment(apartment)">
              <td class="key-cell">{{ apartment.codigoApartamento }}</td>
              <td>{{ apartment.metragem | number:'1.2-2' }} m²</td>
              <td>{{ apartment.andar }}</td>
              <td>{{ apartment.numeroQuartos }}</td>
              <td class="row-actions">
                <p-button icon="pi pi-pencil" [text]="true" [rounded]="true" severity="secondary" ariaLabel="Editar apartamento" (onClick)="$event.stopPropagation(); openEditApartment(apartment)" />
                <p-button icon="pi pi-trash" [text]="true" [rounded]="true" severity="danger" ariaLabel="Excluir apartamento" (onClick)="$event.stopPropagation(); confirmDeleteApartment(apartment)" />
              </td>
            </tr>
          </ng-template>
          <ng-template #emptymessage><tr><td colspan="5"><div class="empty-state">Este edifício ainda não possui apartamentos.</div></td></tr></ng-template>
        </p-table>
      </section>

      </div>
    }

    <p-dialog [header]="paymentsDialogVisible && selectedApartment ? 'Pagamentos do apartamento ' + selectedApartment.codigoApartamento : ''" [visible]="paymentsDialogVisible" (visibleChange)="paymentsDialogVisible = $event" [modal]="true" [draggable]="false" [resizable]="false" [style]="{ width: 'min(760px, 94vw)' }">
      @if (paymentsDialogVisible && selectedApartment) {
        <div class="payments-dialog-heading"><span>Apartamento {{ selectedApartment.codigoApartamento }}</span><p-button label="Novo pagamento" icon="pi pi-plus" (onClick)="openCreatePayment()" /></div>
        <p-table [value]="payments" [loading]="loadingPayments" styleClass="workspace-table payments-table">
          <ng-template #header><tr><th>CÓDIGO</th><th>DATA</th><th>VALOR PAGO</th><th class="action-column">AÇÕES</th></tr></ng-template>
          <ng-template #body let-payment>
            <tr>
              <td class="key-cell">{{ payment.codigoPagamento }}</td>
              <td>{{ payment.dataPagamento | date:'dd/MM/yyyy' }}</td>
              <td class="money-cell">{{ payment.valorPagamento | currency:'BRL':'symbol':'1.2-2':'pt-BR' }}</td>
              <td class="row-actions">
                <p-button icon="pi pi-pencil" [text]="true" [rounded]="true" severity="secondary" ariaLabel="Editar pagamento" (onClick)="openEditPayment(payment)" />
                <p-button icon="pi pi-trash" [text]="true" [rounded]="true" severity="danger" ariaLabel="Excluir pagamento" (onClick)="confirmDeletePayment(payment)" />
              </td>
            </tr>
          </ng-template>
          <ng-template #emptymessage><tr><td colspan="4"><div class="empty-state">Este apartamento ainda não possui pagamentos.</div></td></tr></ng-template>
        </p-table>
      }
    </p-dialog>

    <p-dialog [header]="dialogTitle" [visible]="dialogVisible" (visibleChange)="dialogVisible = $event" [modal]="true" [draggable]="false" [resizable]="false" [style]="{ width: 'min(540px, 94vw)' }">
      @if (dialogVisible && dialogMode === 'edificio') {
        <form [formGroup]="buildingForm" (ngSubmit)="save()" class="record-form">
          <label class="form-field" for="building-name"><span>Nome do edifício <span aria-hidden="true">*</span></span><input pInputText required id="building-name" formControlName="nomeEdificio" /></label>
          <label class="form-field" for="building-floors"><span>Quantidade de andares <span aria-hidden="true">*</span></span><input pInputText required id="building-floors" type="number" min="1" formControlName="andares" /></label>
          <label class="form-field" for="building-city"><span>Cidade <span aria-hidden="true">*</span></span><select pInputText required id="building-city" formControlName="codigoCidade"><option [ngValue]="null" disabled>Selecione a cidade</option>@for (city of cities; track city.codigoCidade) { <option [ngValue]="city.codigoCidade">{{ city.nomeCidade }} · {{ city.estado }}</option> }</select></label>
          <div class="form-actions"><p-button label="Cancelar" severity="secondary" [text]="true" type="button" (onClick)="dialogVisible = false" /><p-button label="Salvar edifício" icon="pi pi-check" type="submit" [disabled]="buildingForm.invalid || saving" [loading]="saving" /></div>
        </form>
      }
      @if (dialogVisible && dialogMode === 'apartamento') {
        <form [formGroup]="apartmentForm" (ngSubmit)="save()" class="record-form">
          <div class="parent-context"><i class="pi pi-building"></i> {{ selectedBuilding?.nomeEdificio }}</div>
          <label class="form-field" for="apartment-area"><span>Metragem (m²) <span aria-hidden="true">*</span></span><input pInputText required id="apartment-area" type="number" min="0.01" step="0.01" formControlName="metragem" /></label>
          <label class="form-field" for="apartment-floor"><span>Andar <span aria-hidden="true">*</span></span><input pInputText required id="apartment-floor" type="number" min="0" formControlName="andar" /></label>
          <label class="form-field" for="apartment-rooms"><span>Número de quartos <span aria-hidden="true">*</span></span><input pInputText required id="apartment-rooms" type="number" min="0" formControlName="numeroQuartos" /></label>
          <div class="form-actions"><p-button label="Cancelar" severity="secondary" [text]="true" type="button" (onClick)="dialogVisible = false" /><p-button label="Salvar apartamento" icon="pi pi-check" type="submit" [disabled]="apartmentForm.invalid || saving" [loading]="saving" /></div>
        </form>
      }
      @if (dialogVisible && dialogMode === 'pagamento') {
        <form [formGroup]="paymentForm" (ngSubmit)="save()" class="record-form">
          <div class="parent-context"><i class="pi pi-th-large"></i> Apartamento {{ selectedApartment?.codigoApartamento }}</div>
          <label class="form-field" for="payment-date"><span>Data do pagamento <span aria-hidden="true">*</span></span><input pInputText required id="payment-date" type="date" formControlName="dataPagamento" /></label>
          <label class="form-field" for="payment-value"><span>Valor pago (R$) <span aria-hidden="true">*</span></span><input pInputText required id="payment-value" type="number" min="0.01" step="0.01" formControlName="valorPagamento" /></label>
          <div class="form-actions"><p-button label="Cancelar" severity="secondary" [text]="true" type="button" (onClick)="dialogVisible = false" /><p-button label="Salvar pagamento" icon="pi pi-check" type="submit" [disabled]="paymentForm.invalid || saving" [loading]="saving" /></div>
        </form>
      }
    </p-dialog>
    <p-confirmdialog />
  `,
  styleUrl: './edificio-workspace.component.scss'
})
export class EdificioWorkspaceComponent {
  private readonly api = inject(ApiResourceService);
  private readonly confirmation = inject(ConfirmationService);
  private readonly messages = inject(MessageService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly changeDetector = inject(ChangeDetectorRef);

  buildings: EdificioDto[] = [];
  cities: CidadeDto[] = [];
  apartments: ApartamentoDto[] = [];
  payments: PagamentoDto[] = [];
  selectedBuilding: EdificioDto | null = null;
  selectedApartment: ApartamentoDto | null = null;
  loadingBuildings = false;
  loadingApartments = false;
  loadingPayments = false;
  saving = false;
  dialogVisible = false;
  paymentsDialogVisible = false;
  dialogMode: DialogMode = 'edificio';
  editingId: number | null = null;

  readonly buildingForm = new FormGroup({
    codigoEdificio: new FormControl<number | null>({ value: null, disabled: true }),
    nomeEdificio: new FormControl('', [Validators.required, Validators.maxLength(50)]),
    andares: new FormControl<number | null>(null, [Validators.required, Validators.min(1)]),
    codigoCidade: new FormControl<number | null>(null, Validators.required)
  });

  readonly apartmentForm = new FormGroup({
    metragem: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)]),
    andar: new FormControl<number | null>(null, [Validators.required, Validators.min(0)]),
    numeroQuartos: new FormControl<number | null>(null, [Validators.required, Validators.min(0)])
  });

  readonly paymentForm = new FormGroup({
    dataPagamento: new FormControl('', Validators.required),
    valorPagamento: new FormControl<number | null>(null, [Validators.required, Validators.min(0.01)])
  });

  get dialogTitle(): string {
    const action = this.editingId === null ? 'Novo' : 'Editar';
    return `${action} ${this.dialogMode}`;
  }

  constructor() {
    this.loadCities();
    this.loadBuildings();
  }

  cityName(codigoCidade: number): string {
    const city = this.cities.find(item => item.codigoCidade === codigoCidade);
    return city ? `${city.nomeCidade}, ${city.estado}` : 'Cidade não encontrada';
  }

  selectBuilding(building: EdificioDto): void {
    this.selectedBuilding = building;
    this.selectedApartment = null;
    this.payments = [];
    this.loadingApartments = true;
    this.api.apartmentsForBuilding(building.codigoEdificio).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: rows => { this.apartments = rows; this.loadingApartments = false; this.changeDetector.markForCheck(); },
      error: () => { this.apartments = []; this.loadingApartments = false; this.changeDetector.markForCheck(); }
    });
  }

  selectApartment(apartment: ApartamentoDto): void {
    this.selectedApartment = apartment;
    this.loadingPayments = true;
    this.api.paymentsForApartment(apartment.codigoApartamento).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: rows => { this.payments = rows; this.loadingPayments = false; this.paymentsDialogVisible = true; this.changeDetector.markForCheck(); },
      error: () => { this.payments = []; this.loadingPayments = false; this.changeDetector.markForCheck(); }
    });
  }

  openCreateBuilding(): void {
    this.dialogMode = 'edificio';
    this.editingId = null;
    this.buildingForm.reset({ codigoEdificio: null, nomeEdificio: '', andares: null, codigoCidade: null });
    this.dialogVisible = true;
  }

  openEditBuilding(building: EdificioDto): void {
    this.dialogMode = 'edificio';
    this.editingId = building.codigoEdificio;
    this.buildingForm.reset(building);
    this.buildingForm.controls.codigoEdificio.disable();
    this.dialogVisible = true;
  }

  openCreateApartment(): void {
    if (!this.selectedBuilding) return;
    this.dialogMode = 'apartamento';
    this.editingId = null;
    this.apartmentForm.reset({ metragem: null, andar: null, numeroQuartos: null });
    this.dialogVisible = true;
  }

  openEditApartment(apartment: ApartamentoDto): void {
    this.dialogMode = 'apartamento';
    this.editingId = apartment.codigoApartamento;
    this.apartmentForm.reset({
      metragem: apartment.metragem,
      andar: apartment.andar,
      numeroQuartos: apartment.numeroQuartos
    });
    this.dialogVisible = true;
  }

  openCreatePayment(): void {
    if (!this.selectedApartment) return;
    this.paymentsDialogVisible = false;
    this.dialogMode = 'pagamento';
    this.editingId = null;
    this.paymentForm.reset({ dataPagamento: '', valorPagamento: null });
    this.dialogVisible = true;
  }

  openEditPayment(payment: PagamentoDto): void {
    this.paymentsDialogVisible = false;
    this.dialogMode = 'pagamento';
    this.editingId = payment.codigoPagamento;
    this.paymentForm.reset({
      dataPagamento: payment.dataPagamento.slice(0, 10),
      valorPagamento: payment.valorPagamento
    });
    this.dialogVisible = true;
  }

  save(): void {
    if (this.saving) return;
    let request: Observable<unknown>;

    if (this.dialogMode === 'edificio') {
      if (this.buildingForm.invalid) return;
      const raw = this.buildingForm.getRawValue();
      const input = this.editingId === null
        ? { nomeEdificio: raw.nomeEdificio, andares: raw.andares, codigoCidade: raw.codigoCidade } as ApiInput
        : raw as ApiInput;
      request = this.editingId === null
        ? this.api.create('edificios', input)
        : this.api.update('edificios', this.editingId, input);
    } else if (this.dialogMode === 'apartamento') {
      if (this.apartmentForm.invalid || !this.selectedBuilding) return;
      const input = this.apartmentForm.getRawValue() as ApiInput;
      request = this.editingId === null
        ? this.api.createApartmentForBuilding(this.selectedBuilding.codigoEdificio, input)
        : this.api.updateApartmentForBuilding(this.selectedBuilding.codigoEdificio, this.editingId, input);
    } else {
      if (this.paymentForm.invalid || !this.selectedApartment) return;
      const raw = this.paymentForm.getRawValue();
      const input = {
        ...raw,
        dataPagamento: raw.dataPagamento ? `${raw.dataPagamento}T00:00:00` : ''
      } as ApiInput;
      request = this.editingId === null
        ? this.api.createPaymentForApartment(this.selectedApartment.codigoApartamento, input)
        : this.api.updatePaymentForApartment(this.selectedApartment.codigoApartamento, this.editingId, input);
    }

    this.saving = true;
    request.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: result => {
        const createdBuildingId = this.dialogMode === 'edificio' && this.editingId === null
          ? (result as EdificioDto).codigoEdificio
          : undefined;
        this.saving = false;
        this.dialogVisible = false;
        this.messages.add({ severity: 'success', summary: 'Registro salvo', detail: 'As alterações foram gravadas.', life: 3000 });
        this.refreshAfterSave(createdBuildingId);
      },
      error: () => { this.saving = false; }
    });
  }

  confirmDeleteBuilding(building: EdificioDto): void {
    this.confirmDelete('edificios', building.codigoEdificio, `Excluir o edifício ${building.nomeEdificio}?`, () => {
      if (this.selectedBuilding?.codigoEdificio === building.codigoEdificio) this.clearSelection();
      this.loadBuildings();
    });
  }

  confirmDeleteApartment(apartment: ApartamentoDto): void {
    this.confirmDelete('apartamentos', apartment.codigoApartamento, `Excluir o apartamento ${apartment.codigoApartamento}?`, () => {
      if (this.selectedApartment?.codigoApartamento === apartment.codigoApartamento) {
        this.selectedApartment = null;
        this.payments = [];
      }
      if (this.selectedBuilding) this.selectBuilding(this.selectedBuilding);
    });
  }

  confirmDeletePayment(payment: PagamentoDto): void {
    this.confirmDelete('pagamentos', payment.codigoPagamento, `Excluir o pagamento ${payment.codigoPagamento}?`, () => {
      if (this.selectedApartment) {
        this.loadingPayments = true;
        this.api.paymentsForApartment(this.selectedApartment.codigoApartamento).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
          next: rows => { this.payments = rows; this.loadingPayments = false; this.paymentsDialogVisible = true; this.changeDetector.markForCheck(); },
          error: () => { this.loadingPayments = false; this.paymentsDialogVisible = true; this.changeDetector.markForCheck(); }
        });
      }
    });
  }

  private loadCities(): void {
    this.api.list('cidades').pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: rows => { this.cities = rows as CidadeDto[]; this.changeDetector.markForCheck(); },
      error: () => { this.cities = []; this.changeDetector.markForCheck(); }
    });
  }

  private loadBuildings(selectId?: number): void {
    this.loadingBuildings = true;
    this.api.list('edificios').pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: rows => {
        this.buildings = rows as EdificioDto[];
        this.loadingBuildings = false;
        this.changeDetector.markForCheck();
        const targetId = selectId ?? this.selectedBuilding?.codigoEdificio;
        const selected = this.buildings.find(item => item.codigoEdificio === targetId);
        if (selected) this.selectBuilding(selected);
      },
      error: () => { this.buildings = []; this.loadingBuildings = false; this.changeDetector.markForCheck(); }
    });
  }

  private refreshAfterSave(createdBuildingId?: number): void {
    if (this.dialogMode === 'edificio') {
      this.loadBuildings(createdBuildingId ?? this.editingId ?? undefined);
    } else if (this.dialogMode === 'apartamento' && this.selectedBuilding) {
      this.selectBuilding(this.selectedBuilding);
    } else if (this.selectedApartment) {
      this.selectApartment(this.selectedApartment);
      this.paymentsDialogVisible = true;
    }
  }

  private clearSelection(): void {
    this.selectedBuilding = null;
    this.selectedApartment = null;
    this.apartments = [];
    this.payments = [];
  }

  private confirmDelete(resource: 'edificios' | 'apartamentos' | 'pagamentos', id: number, message: string, onSuccess: () => void): void {
    this.confirmation.confirm({
      header: 'Confirmar exclusão',
      message: `${message} Esta ação não pode ser desfeita.`,
      icon: 'pi pi-exclamation-triangle',
      acceptLabel: 'Excluir',
      rejectLabel: 'Cancelar',
      acceptButtonStyleClass: 'p-button-danger',
      accept: () => this.api.delete(resource, id).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => { this.messages.add({ severity: 'success', summary: 'Registro excluído', life: 2500 }); onSuccess(); }
      })
    });
  }
}
