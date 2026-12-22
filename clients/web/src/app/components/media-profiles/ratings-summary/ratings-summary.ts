import { DecimalPipe, NgOptimizedImage } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { OmdbRatingsDto } from '@models';

export interface WatchNetRatingSummary {
  readonly average: number;
  readonly count: number;
}

type RatingSourceKey = 'watchnet' | 'user' | 'imdb' | 'rt' | 'meta' | 'tmdb';

interface RatingSourceRow {
  readonly key: RatingSourceKey;
  readonly sourceName: string;
  readonly borderColor: string;
  readonly isMissing: boolean;
  readonly ringScore?: string;
  readonly mainText?: string;
  readonly suffixText?: string;
  readonly subText?: string;
  readonly titleAttr?: string;
}

@Component({
  selector: 'wn-ratings-summary',
  imports: [ NgOptimizedImage ],
  templateUrl: './ratings-summary.html',
  styleUrls: ['../media-profiles.shared.css', './ratings-summary.css'],
})
export class RatingsSummary {
  private readonly decimalPipe = new DecimalPipe('en-US');

  readonly omdbRatings = input<OmdbRatingsDto | null>(null);
  readonly tmdbScore = input<number | null>(null);
  readonly watchNetStats = input<WatchNetRatingSummary | null>(null);
  readonly userScore = input<number | null>(null);
  readonly missingTooltip = input<string>('Brak danych oceny dla tej produkcji');

  protected readonly rows = computed<readonly RatingSourceRow[]>(() => {
    const items: RatingSourceRow[] = [];

    const wn = this.watchNetStats();
    if (wn) {
      items.push({
        key: 'watchnet',
        sourceName: 'Społeczność WatchNet',
        borderColor: 'rgba(127, 82, 255, 0.55)',
        isMissing: false,
        ringScore: this.decimalPipe.transform(wn.average, '1.1-1') ?? '--',
        subText: `${wn.count} ocen`,
      });
    } else {
      items.push({
        key: 'watchnet',
        sourceName: 'Społeczność WatchNet',
        borderColor: 'rgba(127, 82, 255, 0.55)',
        isMissing: true,
        ringScore: '--',
        subText: 'Brak ocen',
      });
    }

    const own = this.userScore();
    if (own !== null) {
      items.push({
        key: 'user',
        sourceName: 'Twoja ocena',
        borderColor: 'rgba(169, 136, 255, 0.52)',
        isMissing: false,
        mainText: this.decimalPipe.transform(own, '1.0-1') ?? String(own),
        suffixText: '/ 10',
        titleAttr: 'Twoja zapisana ocena',
      });
    }

    const omdb = this.omdbRatings();
    const hasImdb = Boolean(omdb?.imdbRating && omdb.imdbRating !== 'N/A');
    const imdbVotes =
      hasImdb && omdb?.imdbVotes && omdb.imdbVotes !== 'N/A'
        ? ` · głosy: ${omdb.imdbVotes}`
        : '';

    items.push({
      key: 'imdb',
      sourceName: 'IMDb',
      borderColor: 'rgba(245, 197, 24, 0.48)',
      isMissing: !hasImdb,
      mainText: hasImdb ? omdb!.imdbRating : '--',
      suffixText: hasImdb ? `/ 10${imdbVotes}` : undefined,
    });

    const rtEntry = omdb?.Ratings.find((r) => r.Source === 'Rotten Tomatoes');
    const rtVal = rtEntry?.Value && rtEntry.Value !== 'N/A' ? rtEntry.Value : null;
    items.push({
      key: 'rt',
      sourceName: 'Rotten Tomatoes',
      borderColor: 'rgba(250, 50, 10, 0.48)',
      isMissing: !rtVal,
      mainText: rtVal ?? '--',
    });

    const metaVal = omdb?.Metascore && omdb.Metascore !== 'N/A' ? omdb.Metascore : null;
    items.push({
      key: 'meta',
      sourceName: 'Metascore',
      borderColor: 'rgba(102, 204, 51, 0.48)',
      isMissing: !metaVal,
      mainText: metaVal ?? '--',
      suffixText: metaVal ? '/ 100' : undefined,
    });

    const tmdb = this.tmdbScore();
    const hasTmdb = tmdb !== null && tmdb > 0;
    items.push({
      key: 'tmdb',
      sourceName: 'TMDB',
      borderColor: 'rgba(1, 180, 228, 0.48)',
      isMissing: !hasTmdb,
      mainText: hasTmdb ? (this.decimalPipe.transform(tmdb, '1.1-1') ?? '--') : '--',
      suffixText: hasTmdb ? '/ 10' : undefined,
    });

    return items;
  });
}
