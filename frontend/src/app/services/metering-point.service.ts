import { HttpClient, HttpResourceRef, httpResource } from '@angular/common/http';
import { Injectable, Signal, inject } from '@angular/core';
import { Observable } from 'rxjs';
import {
  CommodityType,
  CreateMeteringPointRequest,
  MeteringPoint,
} from '../models/metering-point.model';

@Injectable({ providedIn: 'root' })
export class MeteringPointService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/metering-points';

  createListResource(
    commodity: Signal<CommodityType | 'All'>,
    gridArea: Signal<string>,
  ): HttpResourceRef<MeteringPoint[]> {
    return httpResource<MeteringPoint[]>(
      () => {
        const params: Record<string, string> = {};
        const selectedCommodity = commodity();
        const selectedArea = gridArea();

        if (selectedCommodity !== 'All') {
          params['commodity'] = selectedCommodity;
        }
        if (selectedArea !== 'All') {
          params['gridArea'] = selectedArea;
        }

        return {
          url: this.baseUrl,
          params,
        };
      },
      { defaultValue: [] },
    );
  }

  create(payload: CreateMeteringPointRequest): Observable<MeteringPoint> {
    return this.http.post<MeteringPoint>(this.baseUrl, payload);
  }

  delete(id: number): Observable<void> {
    return this.http.delete<void>(`${this.baseUrl}/${id}`);
  }
}
