import { Routes } from '@angular/router';
import { authGuard } from './core/auth';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'tracks' },
  {
    path: 'tracks',
    title: 'Tracks · Track Management',
    loadComponent: () => import('./tracks/track-list').then((m) => m.TrackList),
  },
  {
    // Must come before 'tracks/:id' so "new" isn't read as an id.
    path: 'tracks/new',
    title: 'New track · Track Management',
    canActivate: [authGuard],
    loadComponent: () => import('./tracks/track-create').then((m) => m.TrackCreate),
  },
  {
    path: 'tracks/:id',
    title: 'Track details · Track Management',
    loadComponent: () => import('./tracks/track-detail').then((m) => m.TrackDetail),
  },
  {
    path: 'artists',
    title: 'Artists · Track Management',
    loadComponent: () => import('./artists/artist-list').then((m) => m.ArtistList),
  },
  {
    path: 'login',
    title: 'Log in · Track Management',
    loadComponent: () => import('./auth/login').then((m) => m.Login),
  },
  { path: '**', redirectTo: 'tracks' },
];
