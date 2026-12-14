import { Component, signal, computed, input } from '@angular/core';
import { httpResource } from '@angular/common/http';
import { TmdbMediaPreviewDto } from '@core/models';
import { TMDB_IMAGE_SIZES } from '@core/config/api.constants';
import { NgOptimizedImage } from '@angular/common';

@Component({
  imports: [ /*NgOptimizedImage*/ ],
  selector: 'wn-media-tile',
  styleUrl: './media-tile.css',
  templateUrl: './media-tile.html',
})
export class MediaTile {
  mediaId = input.required<number>();

  media = signal<TmdbMediaPreviewDto | null>(null);

  title = signal<string>("Star Wars");

  posterUrl = computed(() => {
    const path = /*this.movie.value()?.poster_path*/ "/fai0rspsNeJCS69wHNjOdWxcI7P.jpg";
    return path
      ? `https://image.tmdb.org/t/p/${TMDB_IMAGE_SIZES.posterMedium}${path}`
      : '/assets/no-poster.png';
  });

  altText(): string {
    return `Plakat filmu: ${this.title()}`
  }
}
