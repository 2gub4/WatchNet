import { Component, computed, input } from '@angular/core';
import { TmdbCreatedByDto, TmdbCrewMemberDto } from '@models';
import { CreatorTile, CreatorTileItem } from '../creator-tile/creator-tile';

export type MergedCreatorItem = CreatorTileItem;

interface CreatorAccumulator {
  name: string;
  jobs: { label: string; priority: number }[];
  profile_path: string | null;
  bestPriority: number;
  maxEpisodes: number;
  popularity: number;
}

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
    const byPerson = new Map<number, CreatorAccumulator>();

    for (const author of this.createdBy() ?? []) {
      if (!author.name) continue;
      byPerson.set(author.id, {
        name: author.name,
        jobs: [{ label: 'Twórca', priority: -1 }],
        profile_path: author.profile_path ?? null,
        bestPriority: -1,
        maxEpisodes: Number.MAX_SAFE_INTEGER,
        popularity: Number.MAX_SAFE_INTEGER,
      });
    }

    const rawCrew = this.crew() ?? [];
    const expandedJobs: {
      member: TmdbCrewMemberDto;
      job: string;
      priority: number;
    }[] = [];

    for (const member of rawCrew) {
      if (!member.name) continue;
      const individualJobs =
        member.jobs && member.jobs.length > 0
          ? member.jobs
              .map((j) => j?.job?.trim() ?? '')
              .filter((j) => j.length > 0)
          : (member.job ?? '')
              .split(' / ')
              .map((j) => j.trim())
              .filter((j) => j.length > 0);

      for (const job of individualJobs) {
        expandedJobs.push({
          member,
          job,
          priority: this.getCrewPriority(job),
        });
      }
    }

    const hasKeyCreators =
      byPerson.size > 0 || expandedJobs.some((entry) => entry.priority < 10);

    for (const { member, job, priority } of expandedJobs) {
      if (hasKeyCreators && priority >= 10) continue;

      const existing = byPerson.get(member.id);
      const episodes = member.total_episode_count ?? 0;

      if (existing) {
        if (!existing.jobs.some((j) => j.label.toLowerCase() === job.toLowerCase())) {
          existing.jobs.push({ label: job, priority });
        }
        if (priority < existing.bestPriority) {
          existing.bestPriority = priority;
        }
        if (episodes > existing.maxEpisodes && existing.bestPriority >= 0) {
          existing.maxEpisodes = episodes;
        }
        if (member.popularity > existing.popularity && existing.bestPriority >= 0) {
          existing.popularity = member.popularity;
        }
        if (!existing.profile_path && member.profile_path) {
          existing.profile_path = member.profile_path;
        }
      } else {
        byPerson.set(member.id, {
          name: member.name,
          jobs: [{ label: job, priority }],
          profile_path: member.profile_path ?? null,
          bestPriority: priority,
          maxEpisodes: episodes,
          popularity: member.popularity,
        });
      }
    }

    return Array.from(byPerson.entries())
      .sort(
        ([, a], [, b]) =>
          a.bestPriority - b.bestPriority ||
          b.maxEpisodes - a.maxEpisodes ||
          b.popularity - a.popularity,
      )
      .slice(0, this.maxItems())
      .map(([id, info]) => ({
        id,
        name: info.name,
        jobs: [...info.jobs]
          .sort((a, b) => a.priority - b.priority)
          .map((j) => j.label)
          .join(', '),
        profile_path: info.profile_path,
      }));
  });

  private getCrewPriority(job: string): number {
    const normalized = job.trim().toLowerCase();
    if (!normalized) return 10;

    if (
      normalized.includes('director') &&
      !normalized.includes('photography') &&
      !normalized.includes('art') &&
      !normalized.includes('assistant') &&
      !normalized.includes('second unit') &&
      !normalized.includes('casting') &&
      !normalized.includes('stunt') &&
      !normalized.includes('technical') &&
      !normalized.includes('visual effects') &&
      !normalized.includes('animation')
    ) {
      return 0;
    }

    if (
      normalized.includes('screenplay') ||
      normalized.includes('writer') ||
      normalized.includes('teleplay') ||
      normalized === 'story' ||
      normalized === 'creator' ||
      normalized === 'characters' ||
      normalized === 'novel'
    ) {
      return 1;
    }

    if (
      normalized.includes('music composer') ||
      normalized.includes('director of photography')
    ) {
      return 2;
    }

    if (
      normalized === 'showrunner' ||
      normalized === 'executive producer' ||
      normalized === 'producer'
    ) {
      return 3;
    }

    if (normalized.includes('producer')) {
      return 4;
    }

    return 10;
  }
}
