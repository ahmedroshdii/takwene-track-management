import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Subject, map, merge, switchMap } from 'rxjs';
import { AuthService } from '../core/auth';
import { LoadState, toLoadState } from '../core/load-state';
import { TrackDetails } from '../core/models';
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

  protected onUpdated(track: TrackDetails): void {
    this.updated$.next(track);
  }
}
