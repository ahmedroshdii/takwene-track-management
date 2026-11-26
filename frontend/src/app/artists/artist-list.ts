import { Component, inject, signal } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BehaviorSubject, switchMap } from 'rxjs';
import { ArtistsApi } from '../core/artists-api';
import { AuthService } from '../core/auth';
import { FormError, formError, toLoadState } from '../core/load-state';

@Component({
  selector: 'app-artist-list',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './artist-list.html',
})
export class ArtistList {
  private readonly api = inject(ArtistsApi);
  protected readonly auth = inject(AuthService);

  private readonly refresh$ = new BehaviorSubject<void>(undefined);

  protected readonly state = toSignal(
    this.refresh$.pipe(switchMap(() => this.api.getArtists().pipe(toLoadState()))),
    { initialValue: { status: 'loading' } as const },
  );

  // Same rules as CreateArtistRequest on the API; the API re-validates regardless.
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    country: ['', [Validators.required, Validators.pattern(/^[A-Za-z]{2}$/)]],
  });

  protected readonly submitting = signal(false);
  protected readonly error = signal<FormError | null>(null);
  protected readonly created = signal<string | null>(null);

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);
    this.created.set(null);

    this.api.create(this.form.getRawValue()).subscribe({
      next: (artist) => {
        this.created.set(artist.name);
        this.form.reset();
        this.submitting.set(false);
        this.refresh$.next();
      },
      error: (err: unknown) => {
        this.error.set(formError(err));
        this.submitting.set(false);
      },
    });
  }

  protected showError(field: 'name' | 'email' | 'country'): boolean {
    const control = this.form.controls[field];
    return control.touched && control.invalid;
  }
}
