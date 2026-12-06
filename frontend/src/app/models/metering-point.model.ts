export type CommodityType = 'Electricity' | 'Gas' | 'Water';
export type MeteringStatus = 'Active' | 'Disconnected' | 'Pending';
export type MeteringUnit = 'kWh' | 'm3';

export interface MeteringPoint {
  id: number;
  gsrnNumber: string;
  customerName: string;
  address: string;
  gridArea: string;
  commodityType: CommodityType;
  status: MeteringStatus;
  monthlyUsage: number;
  unit: MeteringUnit;
}

export interface CreateMeteringPointRequest {
  gsrnNumber: string;
  customerName: string;
  address: string;
  gridArea: string;
  commodityType: CommodityType;
  status: MeteringStatus;
  monthlyUsage: number;
  unit: MeteringUnit;
}

export interface ProblemDetails {
  title?: string;
  detail?: string;
  status?: number;
  errors?: Record<string, string[]>;
}

export const COMMODITY_OPTIONS: readonly CommodityType[] = ['Electricity', 'Gas', 'Water'];
export const STATUS_OPTIONS: readonly MeteringStatus[] = ['Active', 'Pending', 'Disconnected'];
export const DEFAULT_GRID_AREAS: readonly string[] = ['NO1', 'NO2', 'NO5', 'SE3', 'SE4', 'DK1', 'DK2', 'FI'];
