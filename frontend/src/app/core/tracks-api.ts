import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { CreateTrackRequest, Track, TrackDetails, TrackStatus } from './models';

@Injectable({ providedIn: 'root' })
export class TracksApi {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = '/api/tracks';

  getTracks(
    filter: { status?: TrackStatus | null; artistId?: number | null } = {},
  ): Observable<Track[]> {
    let params = new HttpParams();
    if (filter.status) {
      params = params.set('status', filter.status);
    }
    if (filter.artistId) {
      params = params.set('artistId', filter.artistId);
    }
    return this.http.get<Track[]>(this.baseUrl, { params });
  }

  getTrack(id: number): Observable<TrackDetails> {
    return this.http.get<TrackDetails>(`${this.baseUrl}/${id}`);
  }

  create(request: CreateTrackRequest): Observable<TrackDetails> {
    return this.http.post<TrackDetails>(this.baseUrl, request);
  }

  distribute(id: number, dspIds: number[]): Observable<TrackDetails> {
    return this.http.post<TrackDetails>(`${this.baseUrl}/${id}/distribute`, { dspIds });
  }

  updateStatus(id: number, status: TrackStatus): Observable<TrackDetails> {
    return this.http.patch<TrackDetails>(`${this.baseUrl}/${id}/status`, { status });
  }
}
