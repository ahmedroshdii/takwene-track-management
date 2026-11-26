import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Artist, CreateArtistRequest } from './models';

@Injectable({ providedIn: 'root' })
export class ArtistsApi {
  private readonly http = inject(HttpClient);

  getArtists(): Observable<Artist[]> {
    return this.http.get<Artist[]>('/api/artists');
  }

  create(request: CreateArtistRequest): Observable<Artist> {
    return this.http.post<Artist>('/api/artists', request);
  }
}
