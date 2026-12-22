import { Component, inject, input, computed } from '@angular/core';
import { NgOptimizedImage } from '@angular/common';
import { Router } from '@angular/router';
import { TmdbImageService } from '@shared/tmdb-image.service';
import { TmdbCastMemberDto } from '@core/models';

@Component({
  imports: [ NgOptimizedImage ],
  selector: 'wn-cast-member-tile',
  styleUrl: './cast-member-tile.css',
  templateUrl: './cast-member-tile.html',
})
export class CastMemberTile {
  
  private readonly tmdbImage = inject(TmdbImageService);

  readonly actor = input.required<TmdbCastMemberDto>();

  readonly profilePicUrl = computed<string>(() =>
    this.tmdbImage.getProfileUrl(this.actor()?.profile_path)
  );

}
