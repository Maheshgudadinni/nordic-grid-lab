import { Pipe, PipeTransform } from '@angular/core';
import { MeteringUnit } from '../models/metering-point.model';

@Pipe({
  name: 'unitFormat',
  standalone: true,
})
export class UnitFormatPipe implements PipeTransform {
  private readonly numberFormatter = new Intl.NumberFormat('en-US', {
    minimumFractionDigits: 0,
    maximumFractionDigits: 2,
  });

  transform(value: number | null | undefined, unit?: MeteringUnit | string | null): string {
    if (value === null || value === undefined || Number.isNaN(value)) {
      return '—';
    }

    const formattedValue = this.numberFormatter.format(value);
    const displayUnit = this.formatUnitLabel(unit);

    return displayUnit ? `${formattedValue} ${displayUnit}` : formattedValue;
  }

  private formatUnitLabel(unit?: MeteringUnit | string | null): string {
    switch (unit) {
      case 'kWh':
        return 'kWh';
      case 'm3':
      case 'm³':
        return 'm³';
      default:
        return unit?.trim() ?? '';
    }
  }
}
