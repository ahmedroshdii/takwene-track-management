import { Component, computed, inject, input, output, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { DspsApi } from '../core/dsps-api';
import { errorMessage, toLoadState } from '../core/load-state';
import { ALLOWED_TRANSITIONS, TrackDetails, TrackStatus } from '../core/models';
import { TracksApi } from '../core/tracks-api';

/** Write actions on a track: submit to DSPs and change status. Shown only when logged in. */
@Component({
  selector: 'app-track-actions',
  templateUrl: './track-actions.html',
  styleUrl: './track-actions.css',
})
export class TrackActions {
  private readonly api = inject(TracksApi);

  readonly track = input.required<TrackDetails>();
  /** Emits the updated track returned by the API, so the page can show it without refetching. */
  readonly updated = output<TrackDetails>();

  protected readonly dsps = toSignal(inject(DspsApi).getDsps().pipe(toLoadState()), {
    initialValue: { status: 'loading' } as const,
  });

  /** DSPs with a pending or live distribution can't be submitted again (rejected ones can). */
  protected readonly activeDspIds = computed(
    () =>
      new Set(
        this.track()
          .distributions.filter((d) => d.status !== 'rejected')
          .map((d) => d.dspId),
      ),
  );

  protected readonly nextStatuses = computed(() => ALLOWED_TRANSITIONS[this.track().status]);

  protected readonly selected = signal<ReadonlySet<number>>(new Set());
  protected readonly busy = signal(false);
  protected readonly error = signal<string | null>(null);
  protected readonly success = signal<string | null>(null);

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
      this.error.set('Select at least one DSP.');
      return;
    }

    this.run(this.api.distribute(this.track().id, dspIds), 'Submitted to the selected DSPs.', () =>
      this.selected.set(new Set()),
    );
  }

  protected changeStatus(status: TrackStatus): void {
    this.run(this.api.updateStatus(this.track().id, status), `Status changed to "${status}".`);
  }

  private run(
    request: ReturnType<TracksApi['distribute']>,
    successMessage: string,
    onSuccess?: () => void,
  ): void {
    this.busy.set(true);
    this.error.set(null);
    this.success.set(null);

    request.subscribe({
      next: (track) => {
        onSuccess?.();
        this.success.set(successMessage);
        this.busy.set(false);
        this.updated.emit(track);
      },
      error: (err: unknown) => {
        this.error.set(errorMessage(err));
        this.busy.set(false);
      },
    });
  }
}
