import { NgOptimizedImage } from '@angular/common';
import { Component, computed, inject, input, output } from '@angular/core';
import { Router } from '@angular/router';
import {
  MediaType,
  TmdbMediaPreviewDto,
  getMediaProfileRoute,
  parseMediaType,
} from '@models';
import { TmdbImageService } from '@shared/tmdb-image.service';

@Component({
  imports: [NgOptimizedImage],
  selector: 'wn-media-tile',
  styleUrl: './media-tile.css',
  templateUrl: './media-tile.html',
})
export class MediaTile {
  private readonly router = inject(Router);
  private readonly tmdbImage = inject(TmdbImageService);

  readonly media = input.required<TmdbMediaPreviewDto>();
  readonly mediaType = input<MediaType>();
  readonly priority = input<boolean>(false);
  readonly showWatchlistAction = input<boolean>(false);
  readonly inWatchlist = input<boolean>(false);
  readonly watchlistPending = input<boolean>(false);

  readonly watchlistToggle = output<void>();

  readonly resolvedMediaType = computed<MediaType>(
    () => this.mediaType() ?? parseMediaType(this.media().media_type) ?? MediaType.Movie,
  );

  readonly canToggleWatchlist = computed<boolean>(
    () => this.showWatchlistAction() && this.resolvedMediaType() !== MediaType.Person,
  );

  readonly title = computed<string>(() => {
    const item = this.media();
    return item.title ?? item.name ?? 'Bez tytułu';
  });

  readonly posterUrl = computed<string>(() =>
    this.tmdbImage.getMediaPreviewUrl(this.media(), this.resolvedMediaType()),
  );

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

  protected onWatchlistClick(event: MouseEvent): void {
    event.stopPropagation();
    event.preventDefault();
    if (this.watchlistPending()) return;
    this.watchlistToggle.emit();
  }
}
