import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { ArtistsApi } from '../core/artists-api';
import { FormError, formError, toLoadState } from '../core/load-state';
import { TracksApi } from '../core/tracks-api';

type Field = 'title' | 'artistId' | 'isrc' | 'releaseDate' | 'genre';

@Component({
  selector: 'app-track-create',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './track-create.html',
})
export class TrackCreate {
  private readonly tracksApi = inject(TracksApi);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly artists = toSignal(inject(ArtistsApi).getArtists().pipe(toLoadState()), {
    initialValue: { status: 'loading' } as const,
  });

  // Same rules as CreateTrackRequest on the API; the API re-validates regardless.
  protected readonly form = inject(NonNullableFormBuilder).group({
    title: ['', [Validators.required, Validators.maxLength(200)]],
    // ?artistId=3 (from the Artists page) pre-selects the artist.
    artistId: [Number(this.route.snapshot.queryParamMap.get('artistId')) || 0, Validators.min(1)],
    isrc: [
      '',
      [Validators.required, Validators.pattern(/^[A-Za-z]{2}-?[A-Za-z0-9]{3}-?[0-9]{2}-?[0-9]{5}$/)],
    ],
    releaseDate: ['', Validators.required],
    genre: ['', [Validators.required, Validators.maxLength(50)]],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<FormError | null>(null);

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    const value = this.form.getRawValue();
    this.tracksApi.create({ ...value, artistId: Number(value.artistId) }).subscribe({
      next: (track) => this.router.navigate(['/tracks', track.id]),
      error: (err: unknown) => {
        this.error.set(formError(err));
        this.submitting.set(false);
      },
    });
  }

  protected showError(field: Field): boolean {
    const control = this.form.controls[field];
    return control.touched && control.invalid;
  }
}
