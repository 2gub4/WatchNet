import { DecimalPipe, NgOptimizedImage } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { TmdbTvSeasonSummaryDto } from '@models';
import { TmdbImageService } from '@shared/tmdb-image.service';
import { extractYear, formatPolishPlural } from '../profile.utils';

@Component({
  selector: 'wn-tv-season-tile',
  imports: [NgOptimizedImage, DecimalPipe],
  templateUrl: './tv-season-tile.html',
  styleUrl: './tv-season-tile.css',
})
export class TvSeasonTile {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly season = input.required<TmdbTvSeasonSummaryDto>();
  readonly fallbackPosterPath = input<string | null>(null);

  protected readonly posterUrl = computed<string>(() =>
    this.tmdbImage.getPosterUrl(
      this.season().poster_path ?? this.fallbackPosterPath(),
      'posterSmall',
    ),
  );

  protected readonly seasonBadge = computed<string>(() => {
    const num = this.season().season_number;
    return num === 0 ? 'Specjalne' : `Sezon ${num}`;
  });

  protected readonly showSeparateBadge = computed<boolean>(() => {
    const name = this.season().name.trim().toLowerCase();
    const badge = this.seasonBadge().toLowerCase();
    return name !== badge;
  });

  protected readonly airYear = computed<string | null>(() =>
    extractYear(this.season().air_date),
  );

  protected readonly episodesLabel = computed<string>(() =>
    formatPolishPlural(this.season().episode_count, 'odcinek', 'odcinki', 'odcinków'),
  );
  
}
