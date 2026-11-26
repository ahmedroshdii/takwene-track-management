import { Component, input } from '@angular/core';
import { DistributionStatus, TrackStatus } from '../core/models';

@Component({
  selector: 'app-status-badge',
  template: `<span [class]="'badge badge--' + status()">{{ status() }}</span>`,
  styles: `
    .badge {
      display: inline-block;
      padding: 2px 10px;
      border-radius: 999px;
      font-size: 0.8rem;
      font-weight: 600;
      text-transform: capitalize;
      white-space: nowrap;
    }
    .badge--draft { background: var(--gray-bg); color: var(--gray-fg); }
    .badge--submitted,
    .badge--pending { background: var(--amber-bg); color: var(--amber-fg); }
    .badge--distributed,
    .badge--live { background: var(--green-bg); color: var(--green-fg); }
    .badge--rejected { background: var(--red-bg); color: var(--red-fg); }
  `,
})
export class StatusBadge {
  readonly status = input.required<TrackStatus | DistributionStatus>();
}
