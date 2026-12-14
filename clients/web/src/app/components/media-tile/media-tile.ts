import { Component, inject, computed, input } from '@angular/core';
import { Router } from '@angular/router';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { MediaType, TmdbMediaPreviewDto } from '@core/models';

@Component({
  imports: [],
  selector: 'wn-media-tile',
  styleUrl: './media-tile.css',
  templateUrl: './media-tile.html',
})
export class MediaTile {
  private readonly router = inject(Router);

  readonly media = input.required<TmdbMediaPreviewDto>();
  readonly mediaType = input/*.required*/<MediaType>(MediaType.Movie);

  readonly title = computed<string>(() => {
    const item = this.media();
    return item.title ?? item.name ?? 'Bez tytułu';
  });

  readonly posterUrl = computed<string>(() => {
    const path = this.media().poster_path;
    if (!path) {
      return '/assets/no-poster.png';
    }
    return `${TMDB_IMAGE_BASE_URL}/${TMDB_IMAGE_SIZES.posterMedium}${path}`;
  });

  readonly altText = computed<string>(() => `Plakat: ${this.title()}`);

  goToProfile(): void {
    this.router.navigate(
      [`/${this.resolveMediaType(this.mediaType())}/${this.media().id}`]
    );
  }

  private resolveMediaType(type: MediaType): string {
    return type == MediaType.Movie ? "movie" : type == MediaType.TvSeries ? "tv" : "person";
  }
}
