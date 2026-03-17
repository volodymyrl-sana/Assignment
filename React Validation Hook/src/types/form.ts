import type { ChangeEvent } from 'react';

// Returns null when valid, an error string when invalid.
// Receives the full values map so validators can cross-reference other fields.
export type ValidatorFn = (value: any, values: Record<string, any>) => string | null;

// Validators are evaluated left-to-right; the first failure short-circuits.
export type ValidationSchema<T extends Record<string, any>> = {
  [K in keyof T]?: ValidatorFn[];
};

// null = no error (field is either valid or untouched)
export type FormErrors<T extends Record<string, any>> = {
  [K in keyof T]: string | null;
};

// Covers input, textarea, and select so the hook isn't input-only.
export type FormChangeEvent = ChangeEvent<
  HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement
>;

export interface UseFormValidationReturn<T extends Record<string, any>> {
  values: T;
  errors: FormErrors<T>;
  isValid: boolean;
  handleChange: (e: FormChangeEvent) => void;
  setValue: (field: keyof T, value: any) => void;
  validateForm: () => boolean;
  resetForm: () => void;
}
