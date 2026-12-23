import { Gender } from '@models';

export type UserType = 'visitor' | 'limited' | 'confirmed';

export const USER_TYPES: readonly UserType[] = ['visitor', 'limited', 'confirmed'];

export const SYSTEM_LIST_IDS = {
  favorites: 1,
  watched: 2,
  toWatch: 3,
} as const;

export const LIMITED_ACCOUNT_TOOLTIP = 'Potwierdź adres e-mail by uzyskać pełen dostęp';
export const MISSING_RATING_TOOLTIP = 'Brak danych oceny dla tej produkcji';

export const DEFAULT_CAST_PREVIEW_LIMIT = 10;

export function formatIsoDate(isoDate: string | null | undefined): string {
  if (!isoDate) return '';
  const parts = isoDate.slice(0, 10).split('-');
  if (parts.length !== 3) return isoDate;
  return `${parts[2]}.${parts[1]}.${parts[0]}`;
}

export function extractYear(isoDate: string | null | undefined): string | null {
  return isoDate && isoDate.length >= 4 ? isoDate.slice(0, 4) : null;
}

export function formatRuntimeMinutes(minutes: number | null | undefined): string | null {
  if (!minutes || minutes <= 0) return null;
  const hours = Math.floor(minutes / 60);
  const mins = minutes % 60;
  if (hours === 0) return `${mins}m`;
  return mins > 0 ? `${hours}h ${mins}m` : `${hours}h`;
}

export function formatUsdAmount(amount: number | null | undefined): string | null {
  if (!amount || amount <= 0) return null;
  return new Intl.NumberFormat('pl-PL', {
    style: 'currency',
    currency: 'USD',
    maximumFractionDigits: 0,
  }).format(amount);
}

export function formatPolishNumber(value: number | null | undefined): string | null {
  if (!value || value <= 0) return null;
  return new Intl.NumberFormat('pl-PL').format(value);
}

export function formatEpisodeCode(seasonNumber: number, episodeNumber: number): string {
  const s = String(Math.max(0, seasonNumber)).padStart(2, '0');
  const e = String(Math.max(0, episodeNumber)).padStart(2, '0');
  return `S${s}E${e}`;
}

export function formatPolishPlural(
  count: number,
  one: string,
  few: string,
  many: string,
): string {
  const abs = Math.abs(Math.trunc(count));
  if (abs === 1) return `${count} ${one}`;
  const mod10 = abs % 10;
  const mod100 = abs % 100;
  if (mod10 >= 2 && mod10 <= 4 && (mod100 < 12 || mod100 > 14)) {
    return `${count} ${few}`;
  }
  return `${count} ${many}`;
}

export function calculateAge(
  birthdayIso: string | null | undefined,
  referenceIso?: string | null,
): number | null {
  if (!birthdayIso || birthdayIso.length < 10) return null;
  const birthParts = birthdayIso.slice(0, 10).split('-').map(Number);
  if (birthParts.length !== 3 || birthParts.some(Number.isNaN)) return null;

  let refYear: number;
  let refMonth: number;
  let refDay: number;

  if (referenceIso && referenceIso.length >= 10) {
    const refParts = referenceIso.slice(0, 10).split('-').map(Number);
    if (refParts.length !== 3 || refParts.some(Number.isNaN)) return null;
    [refYear, refMonth, refDay] = refParts;
  } else {
    const now = new Date();
    refYear = now.getFullYear();
    refMonth = now.getMonth() + 1;
    refDay = now.getDate();
  }

  let age = refYear - birthParts[0];
  if (refMonth < birthParts[1] || (refMonth === birthParts[1] && refDay < birthParts[2])) {
    age -= 1;
  }

  return age >= 0 ? age : null;
}

export function sanitizeExternalUrl(
  rawUrl: string | null | undefined,
  httpsOnly = false,
): string | null {
  const trimmed = rawUrl?.trim();
  if (!trimmed) return null;
  if (trimmed.startsWith('https://')) return trimmed;
  if (!httpsOnly && trimmed.startsWith('http://')) return trimmed;
  return null;
}

export function translateMovieStatusPl(status: string | null | undefined): string {
  switch (status?.trim()) {
    case 'Released':
      return 'Wydany';
    case 'Post Production':
      return 'Postprodukcja';
    case 'In Production':
      return 'W produkcji';
    case 'Planned':
      return 'Planowany';
    case 'Rumored':
      return 'Zapowiedziany';
    case 'Canceled':
      return 'Anulowany';
    default:
      return status ?? '';
  }
}

export function translateTvStatusPl(status: string | null | undefined): string {
  switch (status?.trim()) {
    case 'Returning Series':
      return 'Trwający';
    case 'Ended':
      return 'Zakończony';
    case 'Canceled':
      return 'Anulowany';
    case 'In Production':
      return 'W produkcji';
    case 'Planned':
      return 'Planowany';
    case 'Pilot':
      return 'Pilot';
    default:
      return status ?? 'N/A';
  }
}

export function translateTvTypePl(type: string | null | undefined): string | null {
  const raw = type?.trim();
  if (!raw) return null;
  switch (raw) {
    case 'Scripted':
      return 'Fabularny';
    case 'Miniseries':
      return 'Miniserial';
    case 'Documentary':
      return 'Dokumentalny';
    case 'Reality':
      return 'Reality show';
    case 'Talk Show':
      return 'Talk-show';
    case 'News':
      return 'Informacyjny';
    case 'Video':
      return 'Wideo';
    default:
      return raw;
  }
}

export function translateDepartmentPl(department: string | null | undefined): string | null {
  const raw = department?.trim();
  if (!raw) return null;
  switch (raw) {
    case 'Acting':
      return 'Aktorstwo';
    case 'Directing':
      return 'Reżyseria';
    case 'Writing':
      return 'Scenariusz';
    case 'Production':
      return 'Produkcja';
    case 'Sound':
      return 'Muzyka i dźwięk';
    case 'Camera':
      return 'Zdjęcia';
    case 'Editing':
      return 'Montaż';
    case 'Art':
      return 'Scenografia';
    case 'Costume & Make-Up':
      return 'Kostiumy i charakteryzacja';
    case 'Visual Effects':
      return 'Efekty specjalne';
    case 'Creator':
      return 'Twórca';
    case 'Crew':
      return 'Ekipa filmowa';
    default:
      return raw;
  }
}

export function translateGenderPl(gender: Gender | null | undefined): string | null {
  switch (gender) {
    case Gender.Female:
      return 'Kobieta';
    case Gender.Male:
      return 'Mężczyzna';
    case Gender.NonBinary:
      return 'Osoba niebinarna';
    default:
      return null;
  }
}
