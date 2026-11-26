import {
  Component,
  ElementRef,
  Injector,
  afterNextRender,
  inject,
  signal,
  viewChild,
} from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NonNullableFormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { BehaviorSubject, switchMap } from 'rxjs';
import { ArtistsApi } from '../core/artists-api';
import { AuthService } from '../core/auth';
import { FormError, formError, toLoadState } from '../core/load-state';
import { Artist } from '../core/models';

type Field = 'name' | 'email' | 'country';

@Component({
  selector: 'app-artist-list',
  imports: [ReactiveFormsModule, RouterLink],
  templateUrl: './artist-list.html',
})
export class ArtistList {
  private readonly api = inject(ArtistsApi);
  private readonly injector = inject(Injector);
  protected readonly auth = inject(AuthService);

  private readonly nameInput = viewChild<ElementRef<HTMLInputElement>>('nameInput');
  private readonly reload$ = new BehaviorSubject<void>(undefined);

  protected readonly skeletonRows = [1, 2, 3, 4];

  protected readonly state = toSignal(
    this.reload$.pipe(switchMap(() => this.api.getArtists().pipe(toLoadState()))),
    { initialValue: { status: 'loading' } as const },
  );

  // Same rules as CreateArtistRequest on the API; the API re-validates regardless.
  protected readonly form = inject(NonNullableFormBuilder).group({
    name: ['', [Validators.required, Validators.maxLength(200)]],
    email: ['', [Validators.required, Validators.email, Validators.maxLength(256)]],
    country: ['', [Validators.required, Validators.pattern(/^[A-Za-z]{2}$/)]],
  });

  protected readonly formOpen = signal(false);
  protected readonly submitting = signal(false);
  protected readonly error = signal<FormError | null>(null);
  protected readonly created = signal<Artist | null>(null);

  protected openForm(): void {
    this.formOpen.set(true);
    this.created.set(null);
    afterNextRender(() => this.nameInput()?.nativeElement.focus(), { injector: this.injector });
  }

  protected closeForm(): void {
    this.formOpen.set(false);
    this.form.reset();
    this.error.set(null);
  }

  protected retry(): void {
    this.reload$.next();
  }

  protected submit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.submitting.set(true);
    this.error.set(null);

    this.api.create(this.form.getRawValue()).subscribe({
      next: (artist) => {
        this.created.set(artist);
        this.submitting.set(false);
        this.closeForm();
        this.reload$.next();
      },
      error: (err: unknown) => {
        this.error.set(formError(err));
        this.submitting.set(false);
      },
    });
  }

  /** Client-side error first, otherwise the API's message for that field. */
  protected fieldError(field: Field): string | null {
    const control = this.form.controls[field];
    if (control.touched && control.invalid) {
      return CLIENT_ERRORS[field];
    }
    return this.error()?.fields[field] ?? null;
  }

  protected initials(name: string): string {
    return name
      .split(/[\s-]+/)
      .filter(Boolean)
      .slice(0, 2)
      .map((part) => part[0]!.toUpperCase())
      .join('');
  }
}

const CLIENT_ERRORS: Record<Field, string> = {
  name: 'Name is required (max 200 characters).',
  email: 'Enter a valid email address.',
  country: 'Use a 2-letter country code, e.g. EG.',
};
