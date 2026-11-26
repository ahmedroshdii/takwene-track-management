import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Subject, map, merge, switchMap } from 'rxjs';
import { AuthService } from '../core/auth';
import { LoadState, toLoadState } from '../core/load-state';
import { TrackDetails, TrackDistribution } from '../core/models';
import { TracksApi } from '../core/tracks-api';
import { StatusBadge } from '../shared/status-badge';
import { TrackActions } from './track-actions';

@Component({
  selector: 'app-track-detail',
  imports: [RouterLink, DatePipe, StatusBadge, TrackActions],
  templateUrl: './track-detail.html',
  styleUrl: './track-detail.css',
})
export class TrackDetail {
  private readonly api = inject(TracksApi);
  private readonly route = inject(ActivatedRoute);
  protected readonly auth = inject(AuthService);

  /** Updated tracks returned by actions; shown directly, no extra GET. */
  private readonly updated$ = new Subject<TrackDetails>();

  protected readonly state = toSignal(
    this.route.paramMap.pipe(
      map((params) => Number(params.get('id'))),
      switchMap((id) =>
        merge(
          this.api.getTrack(id).pipe(toLoadState()),
          this.updated$.pipe(map((data): LoadState<TrackDetails> => ({ status: 'loaded', data }))),
        ),
      ),
    ),
    { initialValue: { status: 'loading' } as const },
  );

  protected readonly copied = signal(false);

  protected onUpdated(track: TrackDetails): void {
    this.updated$.next(track);
  }

  protected copyIsrc(isrc: string): void {
    navigator.clipboard?.writeText(isrc).then(() => {
      this.copied.set(true);
      setTimeout(() => this.copied.set(false), 1500);
    });
  }

  /** e.g. "2 live · 1 pending · 1 rejected" (only non-zero counts). */
  protected summarize(distributions: TrackDistribution[]): string {
    const counts = { live: 0, pending: 0, rejected: 0 };
    for (const d of distributions) {
      counts[d.status]++;
    }
    return Object.entries(counts)
      .filter(([, n]) => n > 0)
      .map(([status, n]) => `${n} ${status}`)
      .join(' · ');
  }
}
