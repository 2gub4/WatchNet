import { ResolveFn, Routes } from '@angular/router';
import { authGuard } from './core/auth/auth.guard';

export const baseTitle = 'WatchNet';

const userTitleResolver: ResolveFn<string> = (route) => {
  const username = route.paramMap.get('username');
  return username ? `${baseTitle} | ${username}` : `${baseTitle} | Profil użytkownika`;
};

const exploreCategoryTitleResolver: ResolveFn<string> = (route) => {
  const category = route.paramMap.get('category');
  return category ? `${baseTitle} | Odkrywaj: ${category}` : `${baseTitle} | Odkrywaj`;
};

export const routes: Routes = [
  { path: '', redirectTo: 'movies', pathMatch: 'full' },
  { path: 'home', redirectTo: 'movies', pathMatch: 'full' },
  {
    path: 'movies',
    title: `${baseTitle} | Filmy`,
    data: { mediaType: 'movie' },
    loadComponent: () =>
      import('./components/homepage/homepage').then((c) => c.Homepage),
  },
  {
    path: 'tv',
    title: `${baseTitle} | Seriale`,
    data: { mediaType: 'tv' },
    loadComponent: () =>
      import('./components/homepage/homepage').then((c) => c.Homepage),
  },
  {
    path: 'explore',
    children: [
      { path: '', redirectTo: 'search', pathMatch: 'full' },
      {
        path: 'search',
        title: `${baseTitle} | Szukaj i filtruj`,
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
    path: 'movie/:id',
    title: `${baseTitle} | Film`,
    data: { mediaType: 'movie' },
    loadComponent: () =>
      import('./components/media-profiles/movie-profile/movie-profile').then((c) => c.MovieProfile),
  },
  {
    path: 'tv/:id',
    title: `${baseTitle} | Serial`,
    data: { mediaType: 'tv' },
    loadComponent: () =>
      import('./components/media-profiles/tv-profile/tv-profile').then((c) => c.TvProfile),
  },
  {
    path: 'person/:id',
    title: `${baseTitle} | Osoba`,
    data: { mediaType: 'person' },
    loadComponent: () =>
      import('./components/media-profiles/person-profile/person-profile').then((c) => c.PersonProfile),
  },
  {
    path: 'lists',
    title: `${baseTitle} | Moje listy`,
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/lists/user-lists/user-lists').then((c) => c.UserLists),
  },
  {
    path: 'list/:id', //można zmienić na resolver z nazwą w adresie
    title: `${baseTitle} | Lista`,
    loadComponent: () =>
      import('./components/lists/list-details/list-details').then((c) => c.ListDetails),
  },
  {
    path: 'user/:username',
    title: userTitleResolver,
    loadComponent: () =>
      import('./components/account/profile/profile').then((c) => c.UserProfile),
  },
  {
    path: 'settings',
    title: `${baseTitle} | Ustawienia`,
    canActivate: [authGuard],
    loadComponent: () =>
      import('./components/account/settings/settings').then((c) => c.Settings),
  },
  {
    path: 'auth/callback',
    title: `${baseTitle} | Logowanie...`,
    loadComponent: () =>
      import('./components/auth/oauth-callback/oauth-callback').then((c) => c.OauthCallback),
  },
  {
    path: '**',
    title: `${baseTitle} | 404 Nie znaleziono`,
    loadComponent: () =>
      import('./components/not-found/not-found').then((c) => c.NotFound),
  },
];
