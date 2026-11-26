/** Mirrors the API's JSON contracts (enums are camelCase strings). */

export type TrackStatus = 'draft' | 'submitted' | 'distributed';
export type DistributionStatus = 'pending' | 'live' | 'rejected';

export const TRACK_STATUSES: readonly TrackStatus[] = ['draft', 'submitted', 'distributed'];

export interface Track {
  id: number;
  title: string;
  artistId: number;
  artistName: string;
  isrc: string;
  releaseDate: string; // yyyy-MM-dd
  genre: string;
  status: TrackStatus;
}

export interface TrackDistribution {
  id: number;
  dspId: number;
  dspName: string;
  submittedAt: string; // ISO 8601, UTC
  status: DistributionStatus;
}

export interface TrackDetails extends Track {
  distributions: TrackDistribution[];
}

export interface Artist {
  id: number;
  name: string;
  email: string;
  country: string;
}

export interface Dsp {
  id: number;
  name: string;
}

export interface CreateArtistRequest {
  name: string;
  email: string;
  country: string;
}

export interface CreateTrackRequest {
  title: string;
  artistId: number;
  isrc: string;
  releaseDate: string;
  genre: string;
}

export interface TokenResponse {
  accessToken: string;
  tokenType: string;
  expiresAt: string;
}

/**
 * Status changes the API allows. Mirrors Track.AllowedTransitions in the Domain so the UI
 * only offers valid moves; the API stays the source of truth and rejects anything else (422).
 */
export const ALLOWED_TRANSITIONS: Record<TrackStatus, readonly TrackStatus[]> = {
  draft: ['submitted'],
  submitted: ['draft', 'distributed'],
  distributed: [],
};

/** RFC 9457 ProblemDetails as returned by the API. */
export interface ProblemDetails {
  title?: string;
  status?: number;
  detail?: string;
  code?: string;
  errors?: Record<string, string[]>;
}
