import type { ValidatorFn } from '../types/form';

const EMAIL_RE = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

export function required(message = 'This field is required.'): ValidatorFn {
  return (value) => (value.trim() === '' ? message : null);
}

// Skips empty values — pair with required() to catch those.
export function minLength(min: number, message?: string): ValidatorFn {
  return (value) => {
    if (value.trim() === '') return null;
    return value.trim().length < min ? (message ?? `Must be at least ${min} characters.`) : null;
  };
}

// Operates on the raw (untrimmed) value — use for passwords.
export function minLengthStrict(min: number, message?: string): ValidatorFn {
  return (value) => {
    if (value === '') return null;
    return value.length < min ? (message ?? `Must be at least ${min} characters.`) : null;
  };
}

// Skips empty values — pair with required() to catch those.
export function emailFormat(message = 'Enter a valid email address.'): ValidatorFn {
  return (value) => {
    if (value.trim() === '') return null;
    return EMAIL_RE.test(value.trim()) ? null : message;
  };
}

// Cross-field validator. Example: [required(), matches('password', 'Passwords do not match.')]
export function matches(targetField: string, message = 'Fields do not match.'): ValidatorFn {
  return (value, values) => {
    if (value === '') return null;
    return value === values[targetField] ? null : message;
  };
}
