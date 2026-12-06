import { UnitFormatPipe } from './unit-format.pipe';

describe('UnitFormatPipe', () => {
  const pipe = new UnitFormatPipe();

  it('formats kWh values cleanly', () => {
    expect(pipe.transform(1420.5, 'kWh')).toBe('1,420.5 kWh');
  });

  it('converts m3 into m³', () => {
    expect(pipe.transform(315.8, 'm3')).toBe('315.8 m³');
  });

  it('formats zero and handles nullish values', () => {
    expect(pipe.transform(0, 'm3')).toBe('0 m³');
    expect(pipe.transform(null, 'kWh')).toBe('—');
    expect(pipe.transform(undefined, 'm3')).toBe('—');
  });
});
