import { Routes } from '@angular/router';
import {
  userTitleResolver,
  exploreCategoryTitleResolver
} from '@resolvers'

import {
  MEDIA_TYPE_BROWSE_SEGMENT,
  MEDIA_TYPE_PROFILE_SEGMENT,
  MediaType,
} from '@models';
import { authGuard } from './core/auth/auth.guard';
import { environment } from '@env/environment';

export const BASE_TITLE = environment.appBaseTitle;

export const routes: Routes = [
  { path: '', redirectTo: MEDIA_TYPE_BROWSE_SEGMENT[MediaType.Movie], pathMatch: 'full' },
  { path: 'home', redirectTo: MEDIA_TYPE_BROWSE_SEGMENT[MediaType.Movie], pathMatch: 'full' },
  {
    path: MEDIA_TYPE_BROWSE_SEGMENT[MediaType.Movie],
    title: `${BASE_TITLE} | Filmy`,
    data: { mediaType: MediaType.Movie, isFeedPage: true },
    loadComponent: () =>
      import('./components/homepage/homepage').then((c) => c.Homepage),
  },
  {
    path: MEDIA_TYPE_BROWSE_SEGMENT[MediaType.TvSeries],
    title: `${BASE_TITLE} | Seriale`,
    data: { mediaType: MediaType.TvSeries, isFeedPage: true },
    loadComponent: () =>
      import('./components/homepage/homepage').then((c) => c.Homepage),
  },
  {
    path: 'explore',
    children: [
      { path: '', redirectTo: 'search', pathMatch: 'full' },
      {
        path: 'search',
        title: `${BASE_TITLE} | Szukaj i filtruj`,
        loadComponent: () =>
          import('./components/explore/explore-search/explore-search').then((c) => c.ExploreSearch),
      },
      {
        path: ':mediaType/:category',
        title: exploreCategoryTitleResolver,
        loadComponent: () =>
          import('./components/explore/explore-search/explore-search').then((c) => c.ExploreSearch),
      },
    ],
  },
  {
    path: `${MEDIA_TYPE_PROFILE_SEGMENT[MediaType.Movie]}/:id`,
    title: `${BASE_TITLE} | Film`,
    data: { mediaType: MediaType.Movie, isProfilePage: true },
    loadComponent: () =>
      import('./components/media-profiles/movie-profile/movie-profile').then((c) => c.MovieProfile),
  },
  {
    path: `${MEDIA_TYPE_PROFILE_SEGMENT[MediaType.TvSeries]}/:id`,
    title: `${BASE_TITLE} | Serial`,
    data: { mediaType: MediaType.TvSeries, isProfilePage: true },
    loadComponent: () =>
      import('./components/media-profiles/tv-profile/tv-profile').then((c) => c.TvProfile),
  },
  {
    path: `${MEDIA_TYPE_PROFILE_SEGMENT[MediaType.TvSeries]}/:id/season/:seasonNumber`,
    title: `${BASE_TITLE} | Sezon`,
    data: { mediaType: MediaType.TvSeries, isProfilePage: true },
    loadComponent: () =>
      import('./components/media-profiles/tv-season-profile/tv-season-profile').then((c) => c.TvSeasonProfile),
  },
  {
    path: `${MEDIA_TYPE_PROFILE_SEGMENT[MediaType.Person]}/:id`,
    title: `${BASE_TITLE} | Osoba`,
    data: { mediaType: MediaType.Person, isProfilePage: true },
    loadComponent: () =>
      import('./components/media-profiles/person-profile/person-profile').then((c) => c.PersonProfile),
  },
  {
    path: 'user/:username',
    title: userTitleResolver(),
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/users/user-profile/user-profile').then((c) => c.UserProfile),
  },
  {
    path: 'user/:username/lists',
    title: userTitleResolver('lists'),
    canActivate: [authGuard],
    loadComponent: () => 
      import('./components/lists/user-lists/user-lists').then((c) => c.UserLists),
  },
  {
    path: 'user/:username/lists/:id',
    title: userTitleResolver('lists'),
    canActivate: [authGuard],
    loadComponent: () => 
      import('./components/lists/list-details/list-details').then((c) => c.ListDetails),
  },
  {
    path: 'user/:username/ratings',
    title: userTitleResolver('ratings'),
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/ratings/user-ratings/user-ratings').then((c) => c.UserRatings),
  },
  {
    path: 'settings',
    title: `${BASE_TITLE} | Ustawienia`,
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/account/settings/settings').then((c) => c.Settings),
  },
  {
    path: 'auth/callback',
    title: `${BASE_TITLE} | Logowanie...`,
    loadComponent: () =>
      import('./components/auth/oauth-callback/oauth-callback').then((c) => c.OauthCallback),
  },
  {
    path: '**',
    title: `${BASE_TITLE} | 404 Nie znaleziono`,
    loadComponent: () =>
      import('./components/not-found/not-found').then((c) => c.NotFound),
  },
];
