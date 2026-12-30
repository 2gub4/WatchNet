import { AbstractControl, ValidationErrors, ValidatorFn } from '@angular/forms';
import { USER_CONSTRAINTS } from '@models';

export function noWhitespaceValidator(): ValidatorFn {
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const value = control.value;
    if (!value) return null;
    return value.trim().length === 0 ? { whitespace: true } : null;
  };
}

export function strictEmailValidator(): ValidatorFn {
  const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const value = control.value?.trim();
    if (!value) return null;
    return emailRegex.test(value) ? null : { email: true };
  };
}

export function usernameCharactersValidator(): ValidatorFn {
  const allowedPattern = /^[a-zA-Z0-9_-]+$/;
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const value = control.value?.trim();
    if (!value) return null;
    return allowedPattern.test(value) ? null : { invalidUsernameChars: true };
  };
}

export function reservedUsernameValidator(
  reservedNames: readonly string[] = USER_CONSTRAINTS.reservedUserNames,
): ValidatorFn {
  const reserved = new Set(reservedNames.map((name) => name.toLowerCase()));
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const value = control.value?.trim().toLowerCase();
    if (!value) return null;
    return reserved.has(value) ? { reservedUsername: true } : null;
  };
}

export function fullNameValidator(): ValidatorFn {
  const allowedPattern = /^[\p{L}\p{M}\s'-]+$/u;
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const value = control.value?.trim();
    if (!value) return null;
    return allowedPattern.test(value) && /\p{L}/u.test(value) ? null : { invalidFullName: true };
  };
}

export function strongPasswordValidator(): ValidatorFn {
  return (control: AbstractControl<string>): ValidationErrors | null => {
    const value = control.value;
    if (!value) return null;

    const errors: ValidationErrors = {};
    if (!/[a-z]/.test(value)) errors['missingLowercase'] = true;
    if (!/[A-Z]/.test(value)) errors['missingUppercase'] = true;
    if (!/\d/.test(value)) errors['missingDigit'] = true;
    if (!/[^a-zA-Z0-9]/.test(value)) errors['missingSpecial'] = true;

    return Object.keys(errors).length > 0 ? errors : null;
  };
}

export function passwordsMatchValidator(
  passwordControlName: string,
  repeatPasswordControlName: string,
): ValidatorFn {
  return (group: AbstractControl): ValidationErrors | null => {
    const password = group.get(passwordControlName)?.value;
    const repeatPassword = group.get(repeatPasswordControlName)?.value;

    if (!password || !repeatPassword) {
      return null;
    }

    return password === repeatPassword ? null : { passwordMismatch: true };
  };
}

export function birthYearValidator(minYear: number, maxYear: number): ValidatorFn {
  return (control: AbstractControl<number | string | null>): ValidationErrors | null => {
    const rawValue = control.value;
    if (rawValue === null || rawValue === undefined || rawValue === '') {
      return null;
    }

    const parsed = typeof rawValue === 'number' ? rawValue : Number(rawValue);
    if (!Number.isInteger(parsed)) {
      return { invalidBirthYear: true };
    }

    if (parsed < minYear || parsed > maxYear) {
      return { birthYearRange: { min: minYear, max: maxYear } };
    }

    return null;
  };
}