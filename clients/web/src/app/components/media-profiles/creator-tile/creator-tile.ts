import { NgOptimizedImage } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { TmdbImageService } from '@shared/tmdb-image.service';

export interface CreatorTileItem {
  readonly id: number;
  readonly name: string;
  readonly jobs: string;
  readonly profile_path: string | null;
}

@Component({
  selector: 'wn-creator-tile',
  imports: [NgOptimizedImage, RouterLink],
  templateUrl: './creator-tile.html',
  styleUrl: './creator-tile.css',
})
export class CreatorTile {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly creator = input.required<CreatorTileItem>();

  readonly profilePicUrl = computed<string>(() =>
    this.tmdbImage.getProfileUrl(this.creator().profile_path),
  );
}
