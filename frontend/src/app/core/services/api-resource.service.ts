import { HttpClient, HttpParams } from '@angular/common/http';
import { inject, Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { ApartamentoDto, ApiEntity, ApiInput, PagamentoDto, ResourceKey } from '../models/api.models';

const API_URL = 'http://127.0.0.1:5090/api';

@Injectable({ providedIn: 'root' })
export class ApiResourceService {
  private readonly http = inject(HttpClient);

  health(): Observable<{ status: string }> {
    return this.http.get<{ status: string }>(`${API_URL}/health`);
  }

  list(resource: ResourceKey, period?: { dt_inicio: string; dt_termino: string }): Observable<ApiEntity[]> {
    let params = new HttpParams();
    if (period) {
      params = params.set('dt_inicio', period.dt_inicio).set('dt_termino', period.dt_termino);
    }
    return this.http.get<ApiEntity[]>(`${API_URL}/${resource}`, { params });
  }

  create(resource: ResourceKey, input: ApiInput): Observable<ApiEntity> {
    return this.http.post<ApiEntity>(`${API_URL}/${resource}`, input);
  }

  update(resource: ResourceKey, id: number, input: ApiInput): Observable<void> {
    return this.http.put<void>(`${API_URL}/${resource}/${id}`, input);
  }

  delete(resource: ResourceKey, id: number): Observable<void> {
    return this.http.delete<void>(`${API_URL}/${resource}/${id}`);
  }

  apartmentsForBuilding(buildingId: number): Observable<ApartamentoDto[]> {
    return this.http.get<ApartamentoDto[]>(`${API_URL}/edificios/${buildingId}/apartamentos`);
  }

  createApartmentForBuilding(buildingId: number, input: ApiInput): Observable<ApartamentoDto> {
    return this.http.post<ApartamentoDto>(`${API_URL}/edificios/${buildingId}/apartamentos`, input);
  }

  updateApartmentForBuilding(buildingId: number, apartmentId: number, input: ApiInput): Observable<void> {
    return this.http.put<void>(`${API_URL}/edificios/${buildingId}/apartamentos/${apartmentId}`, input);
  }

  paymentsForApartment(apartmentId: number): Observable<PagamentoDto[]> {
    return this.http.get<PagamentoDto[]>(`${API_URL}/apartamentos/${apartmentId}/pagamentos`);
  }

  createPaymentForApartment(apartmentId: number, input: ApiInput): Observable<PagamentoDto> {
    return this.http.post<PagamentoDto>(`${API_URL}/apartamentos/${apartmentId}/pagamentos`, input);
  }

  updatePaymentForApartment(apartmentId: number, paymentId: number, input: ApiInput): Observable<void> {
    return this.http.put<void>(`${API_URL}/apartamentos/${apartmentId}/pagamentos/${paymentId}`, input);
  }
}