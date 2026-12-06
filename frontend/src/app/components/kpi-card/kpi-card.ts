import { ChangeDetectionStrategy, Component, input } from '@angular/core';

@Component({
  selector: 'app-kpi-card',
  standalone: true,
  changeDetection: ChangeDetectionStrategy.OnPush,
  template: `
    <article class="kpi-card" [class]="'kpi-card accent-' + accent()">
      <span class="kpi-label">{{ label() }}</span>
      <strong class="kpi-value">{{ value() }}</strong>
      @if (hint(); as hintText) {
        <span class="kpi-hint">{{ hintText }}</span>
      }
    </article>
  `,
  styles: `
    .kpi-card {
      background: var(--bg-surface);
      border: 1px solid var(--border-subtle);
      border-top: 3px solid var(--brand-primary);
      border-radius: var(--radius-md);
      padding: 1rem 1.125rem;
      box-shadow: var(--shadow-sm);
      display: flex;
      flex-direction: column;
      gap: 0.25rem;
    }
    .kpi-card.accent-electric {
      border-top-color: var(--accent-electric);
    }
    .kpi-card.accent-gas {
      border-top-color: var(--accent-gas);
    }
    .kpi-card.accent-water {
      border-top-color: var(--accent-water);
    }
    .kpi-label {
      font-size: 0.78rem;
      font-weight: 600;
      text-transform: uppercase;
      letter-spacing: 0.04em;
      color: var(--text-muted);
    }
    .kpi-value {
      font-size: 1.45rem;
      font-weight: 700;
      color: var(--text-primary);
    }
    .kpi-hint {
      font-size: 0.8rem;
      color: var(--text-secondary);
    }
  `,
})
export class KpiCardComponent {
  readonly label = input.required<string>();
  readonly value = input.required<string>();
  readonly hint = input<string | null>(null);
  readonly accent = input<'brand' | 'electric' | 'gas' | 'water'>('brand');
}
