import { Gender, Language } from './enums.models';

export interface LoginRequest {
  readonly identifier: string;
  readonly password: string;
}

export interface LoginResponse {
  readonly tokenValue: string;
  readonly expirationTime: string;
  readonly isNewUser?: boolean;
}

export interface RegistrationRequest {
  readonly email: string;
  readonly username: string;
  readonly fullName?: string | null;
  readonly password: string;
  readonly gender: Gender;
  readonly preferredLanguage: Language;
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
