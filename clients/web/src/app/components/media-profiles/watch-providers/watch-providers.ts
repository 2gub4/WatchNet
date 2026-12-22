import { NgOptimizedImage } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { TmdbCountryProvidersDto, TmdbProviderDto } from '@models';
import { TmdbImageService } from '@shared/tmdb-image.service';

interface ResolvedProviderItem {
  readonly id: number;
  readonly name: string;
  readonly logoUrl: string | null;
}

interface ProviderGroupView {
  readonly key: string;
  readonly label: string;
  readonly items: readonly ResolvedProviderItem[];
}

@Component({
  selector: 'wn-watch-providers',
  imports: [NgOptimizedImage],
  templateUrl: './watch-providers.html',
  styleUrls: ['../media-profiles.shared.css', './watch-providers.css'],
})
export class WatchProviders {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly providers = input<TmdbCountryProvidersDto | null>(null);

  protected readonly groups = computed<readonly ProviderGroupView[]>(() => {
    const data = this.providers();
    if (!data) return [];

    const definitions: readonly {
      readonly key: string;
      readonly label: string;
      readonly raw: readonly TmdbProviderDto[] | null;
    }[] = [
      { key: 'flatrate', label: 'Abonament', raw: data.flatrate },
      { key: 'rent', label: 'Wypożyczenie', raw: data.rent },
      { key: 'buy', label: 'Zakup', raw: data.buy },
    ];

    const result: ProviderGroupView[] = [];
    for (const def of definitions) {
      if (!def.raw || def.raw.length === 0) continue;
      result.push({
        key: def.key,
        label: def.label,
        items: def.raw.map((p) => ({
          id: p.provider_id,
          name: p.provider_name,
          logoUrl: this.tmdbImage.getImageUrl(p.logo_path, 'posterSmall'),
        })),
      });
    }

    return result;
  });
}
