import { Component, computed, effect, inject, input, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { Observable } from 'rxjs';
import { DspsApi } from '../core/dsps-api';
import { errorMessage, toLoadState } from '../core/load-state';
import {
  ALLOWED_TRANSITIONS,
  DistributionStatus,
  TRACK_STATUSES,
  TrackDetails,
  TrackStatus,
} from '../core/models';
import { TracksApi } from '../core/tracks-api';
import { StatusBadge } from '../shared/status-badge';

type Busy = 'status' | 'distribute' | null;

/** Write actions on a track: change status and submit to DSPs. Shown only when logged in. */
@Component({
  selector: 'app-track-actions',
  imports: [StatusBadge],
  templateUrl: './track-actions.html',
  styleUrl: './track-actions.css',
})
export class TrackActions {
  private readonly api = inject(TracksApi);

  readonly track = input.required<TrackDetails>();
  /** Emits the updated track returned by the API, so the page can show it without refetching. */
  readonly updated = output<TrackDetails>();

  protected readonly steps = TRACK_STATUSES;

  protected readonly dsps = toSignal(inject(DspsApi).getDsps().pipe(toLoadState()), {
    initialValue: { status: 'loading' } as const,
  });

  /** Latest distribution status per DSP (a rejected DSP may have been resubmitted). */
  protected readonly latestByDsp = computed(() => {
    const latest = new Map<number, DistributionStatus>();
    const sorted = [...this.track().distributions].sort((a, b) =>
      a.submittedAt.localeCompare(b.submittedAt),
    );
    for (const d of sorted) {
      latest.set(d.dspId, d.status);
    }
    return latest;
  });

  protected readonly currentStep = computed(() => TRACK_STATUSES.indexOf(this.track().status));
  protected readonly nextStatuses = computed(() => ALLOWED_TRANSITIONS[this.track().status]);

  protected readonly selected = signal<ReadonlySet<number>>(new Set());
  protected readonly busy = signal<Busy>(null);
  protected readonly confirming = signal<TrackStatus | null>(null);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

  constructor() {
    // A new track (or an updated one) invalidates any pending confirmation.
    effect(() => {
      this.track();
      this.confirming.set(null);
    });
  }

  /** Pending or live on a DSP means it can't be submitted there again. Rejected can be resubmitted. */
  protected isActive(dspId: number): boolean {
    const status = this.latestByDsp().get(dspId);
    return status === 'pending' || status === 'live';
  }

  protected toggle(dspId: number, checked: boolean): void {
    this.selected.update((current) => {
      const next = new Set(current);
      if (checked) {
        next.add(dspId);
      } else {
        next.delete(dspId);
      }
      return next;
    });
  }

  protected distribute(): void {
    const dspIds = [...this.selected()];
    if (dspIds.length === 0) {
      return;
    }
    const label = dspIds.length === 1 ? '1 DSP' : `${dspIds.length} DSPs`;
    this.run('distribute', this.api.distribute(this.track().id, dspIds), `Submitted to ${label}.`, () =>
      this.selected.set(new Set()),
    );
  }

  /** Moving to a status with no way back (distributed) asks for confirmation first. */
  protected changeStatus(status: TrackStatus): void {
    const isFinal = ALLOWED_TRANSITIONS[status].length === 0;
    if (isFinal && this.confirming() !== status) {
      this.confirming.set(status);
      return;
    }
    this.confirming.set(null);
    this.run('status', this.api.updateStatus(this.track().id, status), `Status changed to ${status}.`);
  }

  protected isForward(status: TrackStatus): boolean {
    return TRACK_STATUSES.indexOf(status) > this.currentStep();
  }

  private run(kind: Exclude<Busy, null>, request: Observable<TrackDetails>, message: string, onSuccess?: () => void): void {
    this.busy.set(kind);
    this.error.set(null);
    this.success.set(null);

    request.subscribe({
      next: (track) => {
        onSuccess?.();
        this.busy.set(null);
        this.updated.emit(track);
        this.success.set(message);
      },
      error: (err: unknown) => {
        this.error.set(errorMessage(err));
        this.busy.set(null);
      },
    });
  }
}
