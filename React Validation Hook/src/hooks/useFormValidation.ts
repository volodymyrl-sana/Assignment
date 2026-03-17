import { useState, useCallback, useMemo, useRef } from 'react';
import type {
  ValidationSchema,
  FormErrors,
  FormChangeEvent,
  UseFormValidationReturn,
} from '../types/form';

function runValidators<T extends Record<string, any>>(
  field: keyof T & string,
  values: T,
  schema: ValidationSchema<T>,
): string | null {
  const validators = schema[field];
  if (!validators) return null;
  for (const validate of validators) {
    const error = validate((values as any)[field], values as any);
    if (error !== null) return error;
  }
  return null;
}

function buildErrors<T extends Record<string, any>>(
  values: T,
  schema: ValidationSchema<T>,
): FormErrors<T> {
  return (Object.keys(values) as (keyof T & string)[]).reduce((acc, field) => {
    acc[field] = runValidators(field, values, schema);
    return acc;
  }, {} as FormErrors<T>);
}

export function useFormValidation<T extends Record<string, any>>(
  initialValues: T,
  schema: ValidationSchema<T>,
): UseFormValidationReturn<T> {
  const [values, setValues] = useState<T>(initialValues);
  const [errors, setErrors] = useState<FormErrors<T>>(() =>
    (Object.keys(initialValues) as (keyof T)[]).reduce((acc, k) => {
      acc[k] = null;
      return acc;
    }, {} as FormErrors<T>),
  );

  // Ref keeps callbacks stable without adding `values` to every dep array.
  const valuesRef = useRef<T>(values);
  valuesRef.current = values;

  // Captured once so resetForm stays stable even if the caller passes a new
  // object literal on every render.
  const initialValuesRef = useRef<T>(initialValues);

  const isValid = useMemo(
    () =>
      (Object.keys(values) as (keyof T & string)[]).every(
        (field) => runValidators(field, values, schema) === null,
      ),
    [values, schema],
  );

  // Full schema re-run on every change keeps cross-field validators in sync.
  const handleChange = useCallback(
    (e: FormChangeEvent) => {
      const { name, value } = e.target;
      (valuesRef.current as any)[name] = value;
      setValues(valuesRef.current);
      setErrors(buildErrors(valuesRef.current, schema));
    },
    [schema],
  );

  /** Programmatic setter — useful when a native input event is not available. */
  const setValue = useCallback(
    (field: keyof T, value: string) => {
      const next = { ...valuesRef.current, [field]: value } as T;
      setValues(next);
      setErrors(buildErrors(next, schema));
    },
    [schema],
  );

  const validateForm = useCallback((): boolean => {
    const next = buildErrors(valuesRef.current, schema);
    setErrors(next);
    return (Object.values(next) as (string | null)[]).every((e) => e === null);
  }, [schema]);

  const resetForm = useCallback(() => {
    const init = initialValuesRef.current;
    setValues(init);
    setErrors(
      (Object.keys(init) as (keyof T)[]).reduce((acc, k) => {
        acc[k] = null;
        return acc;
      }, {} as FormErrors<T>),
    );
  }, []);

  return { values, errors, isValid, handleChange, setValue, validateForm, resetForm };
}
