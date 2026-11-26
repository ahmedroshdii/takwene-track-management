import { Component, input } from '@angular/core';
import { DistributionStatus, TrackStatus } from '../core/models';

/** shadcn Badge: rounded-md border px-2 py-0.5 text-xs font-medium, tinted per status. */
@Component({
  selector: 'app-status-badge',
  template: `<span [class]="'badge badge--' + status()">{{ status() }}</span>`,
  styles: `
    .badge {
      display: inline-flex;
      align-items: center;
      padding: 2px 8px;
      border: 1px solid transparent;
      border-radius: var(--radius-md);
      font-size: 0.75rem;
      font-weight: 500;
      line-height: 1.33;
      text-transform: capitalize;
      white-space: nowrap;
    }

    .badge::before {
      content: '';
      width: 6px;
      height: 6px;
      margin-right: 6px;
      border-radius: 50%;
      background: currentColor;
    }

    .badge--draft {
      border-color: var(--border);
      background: var(--secondary);
      color: var(--muted-foreground);
    }

    .badge--submitted,
    .badge--pending {
      --tone: var(--warning);
    }

    .badge--distributed,
    .badge--live {
      --tone: var(--success);
    }

    .badge--rejected {
      --tone: var(--destructive);
    }

    .badge--submitted,
    .badge--pending,
    .badge--distributed,
    .badge--live,
    .badge--rejected {
      border-color: color-mix(in oklch, var(--tone) 25%, transparent);
      background: color-mix(in oklch, var(--tone) 10%, transparent);
      color: var(--tone);
    }
  `,
})
export class StatusBadge {
  readonly status = input.required<TrackStatus | DistributionStatus>();
}
