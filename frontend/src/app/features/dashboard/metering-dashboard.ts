import {
  ChangeDetectionStrategy,
  Component,
  computed,
  inject,
  signal,
} from '@angular/core';
import {
  FormField,
  form,
  min,
  minLength,
  pattern,
  required,
  submit,
} from '@angular/forms/signals';
import { firstValueFrom } from 'rxjs';
import { KpiCardComponent } from '../../components/kpi-card/kpi-card';
import { extractProblemMessage } from '../../interceptors/problem-details.interceptor';
import {
  COMMODITY_OPTIONS,
  CommodityType,
  DEFAULT_GRID_AREAS,
  MeteringPoint,
  MeteringStatus,
  MeteringUnit,
  STATUS_OPTIONS,
} from '../../models/metering-point.model';
import { UnitFormatPipe } from '../../pipes/unit-format.pipe';
import { MeteringPointService } from '../../services/metering-point.service';

interface CreateMeteringPointFormModel {
  gsrnNumber: string;
  customerName: string;
  address: string;
  gridArea: string;
  commodityType: CommodityType;
  status: MeteringStatus;
  monthlyUsage: number;
}

const INITIAL_CREATE_MODEL: CreateMeteringPointFormModel = {
  gsrnNumber: '',
  customerName: '',
  address: '',
  gridArea: 'NO1',
  commodityType: 'Electricity',
  status: 'Active',
  monthlyUsage: 0,
};

@Component({
  selector: 'app-metering-dashboard',
  standalone: true,
  imports: [KpiCardComponent, UnitFormatPipe, FormField],
  changeDetection: ChangeDetectionStrategy.OnPush,
  templateUrl: './metering-dashboard.html',
  styleUrl: './metering-dashboard.css',
})
export class MeteringDashboardComponent {
  private readonly meteringPointService = inject(MeteringPointService);
  private readonly unitFormatter = new UnitFormatPipe();

  protected readonly commodityOptions = COMMODITY_OPTIONS;
  protected readonly statusOptions = STATUS_OPTIONS;

  protected readonly selectedCommodity = signal<CommodityType | 'All'>('All');
  protected readonly selectedGridArea = signal<string>('All');
  protected readonly searchQuery = signal<string>('');
  protected readonly showCreatePanel = signal<boolean>(false);
  protected readonly actionError = signal<string | null>(null);
  protected readonly actionSuccess = signal<string | null>(null);
  protected readonly deletingId = signal<number | null>(null);

  protected readonly meteringPointsResource = this.meteringPointService.createListResource(
    this.selectedCommodity,
    this.selectedGridArea,
  );

  protected readonly createModel = signal<CreateMeteringPointFormModel>({ ...INITIAL_CREATE_MODEL });

  protected readonly createForm = form(this.createModel, (path) => {
    required(path.gsrnNumber, { message: 'GSRN number is required.' });
    pattern(path.gsrnNumber, /^\d{8,32}$/, { message: 'GSRN must be 8 to 32 digits.' });
    required(path.customerName, { message: 'Customer name is required.' });
    minLength(path.customerName, 2, { message: 'Customer name must be at least 2 characters.' });
    required(path.address, { message: 'Address is required.' });
    minLength(path.address, 4, { message: 'Address must be at least 4 characters.' });
    required(path.gridArea, { message: 'Grid area is required.' });
    min(path.monthlyUsage, 0, { message: 'Monthly usage cannot be negative.' });
  });

  protected readonly derivedUnit = computed<MeteringUnit>(() =>
    this.createModel().commodityType === 'Electricity' ? 'kWh' : 'm3',
  );

  protected readonly allPoints = computed<MeteringPoint[]>(
    () => this.meteringPointsResource.value() ?? [],
  );

  protected readonly availableGridAreas = computed<string[]>(() => {
    const areas = new Set<string>(DEFAULT_GRID_AREAS);
    for (const point of this.allPoints()) {
      areas.add(point.gridArea);
    }
    return Array.from(areas).sort((a, b) => a.localeCompare(b));
  });

  protected readonly filteredPoints = computed<MeteringPoint[]>(() => {
    const query = this.searchQuery().trim().toLowerCase();
    const points = this.allPoints();
    if (!query) {
      return points;
    }

    return points.filter(
      (point) =>
        point.gsrnNumber.toLowerCase().includes(query) ||
        point.customerName.toLowerCase().includes(query) ||
        point.address.toLowerCase().includes(query) ||
        point.gridArea.toLowerCase().includes(query),
    );
  });

  protected readonly kpis = computed(() => {
    const points = this.filteredPoints();
    let activeCount = 0;
    let pendingCount = 0;
    let disconnectedCount = 0;
    let electricityKwh = 0;
    let volumeM3 = 0;

    for (const point of points) {
      if (point.status === 'Active') {
        activeCount++;
      } else if (point.status === 'Pending') {
        pendingCount++;
      } else {
        disconnectedCount++;
      }

      if (point.unit === 'kWh') {
        electricityKwh += point.monthlyUsage;
      } else {
        volumeM3 += point.monthlyUsage;
      }
    }

    return {
      totalCount: points.length,
      activeCount,
      pendingCount,
      disconnectedCount,
      electricityLabel: this.unitFormatter.transform(electricityKwh, 'kWh'),
      volumeLabel: this.unitFormatter.transform(volumeM3, 'm3'),
    };
  });

  protected readonly resourceErrorMessage = computed<string | null>(() => {
    const err = this.meteringPointsResource.error();
    return err ? extractProblemMessage(err) : null;
  });

  protected setCommodityFilter(commodity: CommodityType | 'All'): void {
    this.selectedCommodity.set(commodity);
  }

  protected onGridAreaChange(event: Event): void {
    const target = event.target as HTMLSelectElement;
    this.selectedGridArea.set(target.value);
  }

  protected onSearchInput(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.searchQuery.set(target.value);
  }

  protected resetFilters(): void {
    this.selectedCommodity.set('All');
    this.selectedGridArea.set('All');
    this.searchQuery.set('');
  }

  protected toggleCreatePanel(): void {
    this.actionError.set(null);
    this.showCreatePanel.update((open) => !open);
  }

  protected async onCreateSubmit(event: Event): Promise<void> {
    event.preventDefault();
    this.actionError.set(null);
    this.actionSuccess.set(null);

    await submit(this.createForm, async (fieldTree) => {
      const value = fieldTree().value();
      try {
        const created = await firstValueFrom(
          this.meteringPointService.create({
            ...value,
            gridArea: value.gridArea.trim().toUpperCase(),
            unit: this.derivedUnit(),
          }),
        );
        this.createModel.set({ ...INITIAL_CREATE_MODEL });
        this.showCreatePanel.set(false);
        this.actionSuccess.set(`Registered metering point ${created.gsrnNumber} (${created.gridArea}).`);
        this.meteringPointsResource.reload();
      } catch (err) {
        this.actionError.set(extractProblemMessage(err));
      }
    });
  }

  protected async onDeletePoint(point: MeteringPoint): Promise<void> {
    this.actionError.set(null);
    this.actionSuccess.set(null);
    this.deletingId.set(point.id);

    try {
      await firstValueFrom(this.meteringPointService.delete(point.id));
      this.actionSuccess.set(`Removed metering point ${point.gsrnNumber}.`);
      this.meteringPointsResource.reload();
    } catch (err) {
      this.actionError.set(extractProblemMessage(err));
    } finally {
      this.deletingId.set(null);
    }
  }
}
