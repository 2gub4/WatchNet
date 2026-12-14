import { Component, computed, input } from '@angular/core';
import { TMDB_IMAGE_BASE_URL, TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { TmdbMediaPreviewDto } from '@core/models';

@Component({
  imports: [],
  selector: 'wn-media-tile',
  styleUrl: './media-tile.css',
  templateUrl: './media-tile.html',
})
export class MediaTile {
  readonly media = input.required<TmdbMediaPreviewDto>();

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
}
