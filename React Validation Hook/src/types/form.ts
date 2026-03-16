import type { ChangeEvent } from 'react';

// Returns null when valid, an error string when invalid.
// Receives the full values map so validators can cross-reference other fields.
export type ValidatorFn = (value: string, values: Record<string, string>) => string | null;

// Validators are evaluated left-to-right; the first failure short-circuits.
export type ValidationSchema<T extends Record<string, string>> = {
  [K in keyof T]?: ValidatorFn[];
};

// null = no error (field is either valid or untouched)
export type FormErrors<T extends Record<string, string>> = {
  [K in keyof T]: string | null;
};

// Covers input, textarea, and select so the hook isn't input-only.
export type FormChangeEvent = ChangeEvent<
  HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement
>;

export interface UseFormValidationReturn<T extends Record<string, string>> {
  values: T;
  errors: FormErrors<T>;
  isValid: boolean;
  handleChange: (e: FormChangeEvent) => void;
  setValue: (field: keyof T, value: string) => void;
  validateForm: () => boolean;
  resetForm: () => void;
}
