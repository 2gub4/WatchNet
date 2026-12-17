import { Component, computed, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import {
  MediaType,
  TmdbMediaPreviewDto,
  getMediaProfileRoute,
  parseMediaType,
} from '@models';

@Component({
  imports: [],
  selector: 'wn-media-tile',
  styleUrl: './media-tile.css',
  templateUrl: './media-tile.html',
})
export class MediaTile {
  private readonly router = inject(Router);

  readonly media = input.required<TmdbMediaPreviewDto>();
  readonly mediaType = input<MediaType>();

  readonly resolvedMediaType = computed<MediaType>(
    () => this.mediaType() ?? parseMediaType(this.media().media_type) ?? MediaType.Movie,
  );

  readonly title = computed<string>(() => {
    const item = this.media();
    return item.title ?? item.name ?? 'Bez tytułu';
  });

  readonly posterUrl = computed<string>(() => {
    const item = this.media();
    const path =
      this.resolvedMediaType() === MediaType.Person
        ? (item.profile_path ?? item.poster_path)
        : (item.poster_path ?? item.profile_path);

    if (!path) {
      return '/assets/no-poster.png';
    }
    return `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.posterMedium}${path}`;
  });

  readonly altText = computed<string>(() =>
    this.resolvedMediaType() === MediaType.Person
      ? `Zdjęcie: ${this.title()}`
      : `Plakat: ${this.title()}`,
  );

  goToProfile(): void {
    void this.router.navigate(
      getMediaProfileRoute(this.resolvedMediaType(), this.media().id),
    );
  }
}
