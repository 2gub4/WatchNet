import { Gender, Language } from './enums.models';

export type UserType = 'visitor' | 'limited' | 'confirmed';

export interface LoginRequest {
  readonly identifier: string;
  readonly password: string;
}

export interface LoginResponse {
  readonly tokenValue: string;
  readonly expirationTime: string;
  readonly userLang?: string;
  readonly isNewUser?: boolean;
  readonly returnUrl?: string | null;
}

export interface AccountCompletionRequest {
  readonly username?: string | null;
  readonly fullName?: string | null;
  readonly gender?: Gender | null;
  readonly preferredLanguage?: Language | null;
  readonly birthYear?: number | null;
  readonly subscribesNewsletter?: boolean | null;
  readonly isProfilePublic?: boolean | null;
}

export interface RegistrationRequest {
  readonly email: string;
  readonly username: string;
  readonly fullName?: string | null;
  readonly password: string;
  readonly gender?: Gender;
  readonly preferredLanguage?: Language;
  readonly birthYear?: number | null;
  readonly subscribesNewsletter?: boolean;
  readonly isProfilePublic?: boolean;
}

export interface ResendEmailConfirmationRequest {
  readonly email: string;
}

export interface ForgotPasswordRequest {
  readonly email: string;
}

export interface ResetPasswordRequest {
  readonly userId: string;
  readonly token: string;
  readonly newPassword: string;
  readonly confirmPassword: string;
}

export interface ChangePasswordRequest {
  readonly currentPassword: string;
  readonly newPassword: string;
  readonly confirmPassword: string;
}

export type CurrentUserClaims = Readonly<Record<string, string>>;

export interface CurrentUserInfo {
  readonly id: string;
  readonly userName: string;
  readonly email: string;
  readonly emailConfirmed: boolean;
  readonly hasPassword: boolean;
  readonly fullName: string | null;
  readonly birthYear: number | null;
  readonly profilePicturePath: string | null;
  readonly gender: Gender;
  readonly preferredLanguage: Language;
  readonly isProfilePublic: boolean;
  readonly subscribesNewsletter: boolean;
}

export interface CurrentUserStats {
  readonly registrationDate: string;
  readonly totalSignIns: number;
  readonly sharedRatings: number;
  readonly listsCount: number;
  readonly totalFavourites: number;
  readonly moviesWatched: number;
  readonly tvSeriesWatched: number;
}

export interface CurrentUserData {
  readonly userInfo: CurrentUserInfo;
  readonly stats: CurrentUserStats;
}

export type GoogleOAuthError =
  | 'cancelled'
  | 'account-locked'
  | 'unverified-email'
  | 'missing-email'
  | 'provider-error'
  | 'account-linking-failed'
  | 'registration-failed'
  | 'sign-in-not-allowed'
  | 'login-failed'
  | 'popup-blocked';

export type GoogleOAuthBroadcastMessage =
  | {
      readonly token: string;
      readonly tokenExpiration: string;
      readonly firstSignIn: boolean;
    }
  | {
      readonly error: string;
    };
