import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { Dsp } from './models';

@Injectable({ providedIn: 'root' })
export class DspsApi {
  private readonly http = inject(HttpClient);

  getDsps(): Observable<Dsp[]> {
    return this.http.get<Dsp[]>('/api/dsps');
  }
}
