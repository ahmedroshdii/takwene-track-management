import { DatePipe } from '@angular/common';
import { Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { map, switchMap } from 'rxjs';
import { AuthService } from '../core/auth';
import { toLoadState } from '../core/load-state';
import { TRACK_STATUSES, TrackStatus } from '../core/models';
import { TracksApi } from '../core/tracks-api';
import { StatusBadge } from '../shared/status-badge';

interface ListFilter {
  status: TrackStatus | null;
  artistId: number | null;
}

@Component({
  selector: 'app-track-list',
  imports: [RouterLink, DatePipe, StatusBadge],
  templateUrl: './track-list.html',
  styleUrl: './track-list.css',
})
export class TrackList {
  private readonly api = inject(TracksApi);
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  protected readonly auth = inject(AuthService);

  protected readonly statuses = TRACK_STATUSES;

  /** Filters live in the URL (?status=draft&artistId=2) so they survive refresh and back/forward. */
  private readonly filter$ = this.route.queryParamMap.pipe(
    map(
      (params): ListFilter => ({
        status: parseStatus(params.get('status')),
        artistId: parseId(params.get('artistId')),
      }),
    ),
  );

  protected readonly filter = toSignal(this.filter$, {
    initialValue: { status: null, artistId: null } as ListFilter,
  });

  protected readonly state = toSignal(
    this.filter$.pipe(switchMap((filter) => this.api.getTracks(filter).pipe(toLoadState()))),
    { initialValue: { status: 'loading' } as const },
  );

  protected onStatusChange(value: string): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { status: parseStatus(value) },
      queryParamsHandling: 'merge',
    });
  }

  protected clearArtist(): void {
    this.router.navigate([], {
      relativeTo: this.route,
      queryParams: { artistId: null },
      queryParamsHandling: 'merge',
    });
  }
}

function parseStatus(value: string | null): TrackStatus | null {
  return TRACK_STATUSES.includes(value as TrackStatus) ? (value as TrackStatus) : null;
}

function parseId(value: string | null): number | null {
  const id = Number(value);
  return Number.isInteger(id) && id > 0 ? id : null;
}
