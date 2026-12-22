import { Component, computed, input } from '@angular/core';
import { TmdbCreatedByDto, TmdbCrewMemberDto } from '@models';
import { CreatorTile, CreatorTileItem } from '../creator-tile/creator-tile';

export type MergedCreatorItem = CreatorTileItem;

@Component({
  selector: 'wn-creators',
  imports: [CreatorTile],
  templateUrl: './creators.html',
  styleUrls: ['../media-profiles.shared.css', './creators.css'],
})
export class Creators {
  readonly crew = input<readonly TmdbCrewMemberDto[] | null>(null);
  readonly createdBy = input<readonly TmdbCreatedByDto[] | null>(null);
  readonly maxItems = input<number>(6);

  protected readonly creators = computed<readonly MergedCreatorItem[]>(() => {
    const byPerson = new Map<
      number,
      { name: string; jobs: string[]; profile_path: string | null }
    >();

    for (const author of this.createdBy() ?? []) {
      if (!author.name) continue;
      byPerson.set(author.id, {
        name: author.name,
        jobs: ['Twórca'],
        profile_path: author.profile_path ?? null,
      });
    }

    for (const member of this.crew() ?? []) {
      const job = member.job?.trim();
      if (!job || !member.name) continue;

      const existing = byPerson.get(member.id);
      if (existing) {
        if (!existing.jobs.includes(job)) {
          existing.jobs.push(job);
        }
        if (!existing.profile_path && member.profile_path) {
          existing.profile_path = member.profile_path;
        }
      } else {
        byPerson.set(member.id, {
          name: member.name,
          jobs: [job],
          profile_path: member.profile_path ?? null,
        });
      }
    }

    return Array.from(byPerson.entries())
      .slice(0, this.maxItems())
      .map(([id, info]) => ({
        id,
        name: info.name,
        jobs: info.jobs.join(', '),
        profile_path: info.profile_path,
      }));
  });
}
