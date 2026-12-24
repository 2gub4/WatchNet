import { NgOptimizedImage } from '@angular/common';
import { Component, computed, inject, input } from '@angular/core';
import { TmdbProductionCompanyDto } from '@models';
import { TmdbImageService } from '@shared/tmdb-image.service';

export interface ProductionFact {
  readonly label: string;
  readonly value: string;
  readonly href?: string;
  readonly uppercase?: boolean;
}

export interface StudioLogoTile {
  readonly id: number;
  readonly name: string;
  readonly originCountry: string | null;
  readonly logoUrl: string;
}

export interface StudioTextTile {
  readonly id: number;
  readonly name: string;
  readonly initials: string;
  readonly originCountry: string | null;
}

const MAX_COMPANY_LOGO_TILES = 6;

@Component({
  selector: 'wn-production-details',
  imports: [NgOptimizedImage],
  templateUrl: './production-details.html',
  styleUrls: ['../media-profiles.shared.css', './production-details.css'],
})
export class ProductionDetails {
  private readonly tmdbImage = inject(TmdbImageService);

  readonly heading = input<string>('Szczegóły produkcji');
  readonly facts = input<readonly ProductionFact[]>([]);
  readonly companies = input<readonly TmdbProductionCompanyDto[] | null>(null);
  readonly companiesHeading = input<string>('Wytwórnie');

  protected readonly companyLogoTiles = computed<readonly StudioLogoTile[]>(() => {
    const list = this.companies() ?? [];
    const tiles: StudioLogoTile[] = [];

    for (const company of list) {
      if (tiles.length >= MAX_COMPANY_LOGO_TILES) break;
      const logoUrl = this.resolveLogoUrl(company);
      if (logoUrl && company.name) {
        tiles.push({
          id: company.id,
          name: company.name,
          originCountry: company.origin_country,
          logoUrl,
        });
      }
    }

    return tiles;
  });

  protected readonly companiesWithoutLogos = computed<readonly StudioTextTile[]>(() => {
    const list = this.companies() ?? [];
    const tiles: StudioTextTile[] = [];

    for (const company of list) {
      const name = company.name?.trim();
      if (!name || this.resolveLogoUrl(company)) continue;
      tiles.push({
        id: company.id,
        name,
        initials: this.extractInitials(name),
        originCountry: company.origin_country?.trim() || null,
      });
    }

    return tiles;
  });

  protected readonly hasContent = computed<boolean>(
    () =>
      this.facts().length > 0 ||
      this.companyLogoTiles().length > 0 ||
      this.companiesWithoutLogos().length > 0,
  );

  private resolveLogoUrl(company: TmdbProductionCompanyDto): string | null {
    return this.tmdbImage.getImageUrl(company.logo_path, 'posterMedium');
  }

  private extractInitials(name: string): string {
    const words = name.split(/[\s\-/]+/).filter(Boolean);
    if (words.length >= 2) {
      return `${words[0][0]}${words[1][0]}`.toUpperCase();
    }
    return name.slice(0, 2).toUpperCase();
  }
}
