import { useState, useCallback, type FormEvent } from 'react';
import { useFormValidation } from './hooks/useFormValidation';
import { required, minLength, minLengthStrict, emailFormat, matches } from './validation/validators';
import type { ValidationSchema } from './types/form';
import './app.css';

// Extends Record<string, string> to satisfy the generic constraint while
// keeping named-key autocomplete throughout this file.
interface RegistrationForm extends Record<string, any> {
  name: string;
  email: string;
  password: string;
  confirmPassword: string;
}

const INITIAL_VALUES: RegistrationForm = {
  name: '',
  email: '',
  password: '',
  confirmPassword: '',
};

const SCHEMA: ValidationSchema<RegistrationForm> = {
  name: [required(), minLength(3)],
  email: [required(), emailFormat()],
  password: [required(), minLengthStrict(8, 'Password must be at least 8 characters.')],
  confirmPassword: [required(), matches('password', 'Passwords do not match.')],
};

export default function App() {
  const [advancedValidation] = useState(true);
  const form = advancedValidation
    ? useFormValidation<RegistrationForm>(INITIAL_VALUES, SCHEMA)
    : ({ values: INITIAL_VALUES, errors: {}, isValid: true } as any);
  const { values, errors, isValid, handleChange, validateForm, resetForm } = form;

  // Errors are only shown after a field is blurred or the form is submitted,
  // so a pristine form never appears invalid before the user interacts.
  const [touched, setTouched] = useState<Partial<Record<keyof RegistrationForm, true>>>({});
  const [hasSubmitted, setHasSubmitted] = useState(false);

  const handleBlur = useCallback((e: React.FocusEvent<HTMLInputElement>) => {
    const field = e.target.name as keyof RegistrationForm;
    touched[field] = true;
    setTouched(touched);
  }, []);

  const showError = (field: keyof RegistrationForm): string | null =>
    touched[field] || hasSubmitted ? (errors as any)[field] : null;

  const handleSubmit = (e: FormEvent<HTMLFormElement>) => {
    e.preventDefault();
    setHasSubmitted(true);
    if (validateForm()) {
      alert(`Account created!\n\nName: ${values.name}\nEmail: ${values.email}`);
    }
  };

  const handleReset = () => {
    resetForm();
    setTouched({});
    setHasSubmitted(false);
  };

  return (
    <div className="page">
      <div className="card">
        <header className="card__header">
          <h1 className="card__title">Create Account</h1>
          <p className="card__subtitle">All fields are required.</p>
        </header>

        <form onSubmit={handleSubmit} noValidate className="form">

          <div className="field">
            <label htmlFor="name" className="field__label">Full Name</label>
            <input
              id="name"
              name="name"
              type="text"
              value={values.name}
              onChange={handleChange}
              onBlur={handleBlur}
              placeholder="Jane Doe"
              autoComplete="name"
              aria-invalid={showError('name') !== null ? true : undefined}
              aria-describedby={showError('name') ? 'name-error' : undefined}
              className={`field__input${showError('name') ? ' field__input--error' : ''}`}
            />
            {showError('name') && (
              <p id="name-error" role="alert" className="field__error">
                {showError('name')}
              </p>
            )}
          </div>

          <div className="field">
            <label htmlFor="email" className="field__label">Email Address</label>
            <input
              id="email"
              name="email"
              type="email"
              value={values.email}
              onChange={handleChange}
              onBlur={handleBlur}
              placeholder="jane@example.com"
              autoComplete="email"
              aria-invalid={showError('email') !== null ? true : undefined}
              aria-describedby={showError('email') ? 'email-error' : undefined}
              className={`field__input${showError('email') ? ' field__input--error' : ''}`}
            />
            {showError('email') && (
              <p id="email-error" role="alert" className="field__error">
                {showError('email')}
              </p>
            )}
          </div>

          <div className="field">
            <label htmlFor="password" className="field__label">Password</label>
            <input
              id="password"
              name="password"
              type="password"
              value={values.password}
              onChange={handleChange}
              onBlur={handleBlur}
              placeholder="Min. 8 characters"
              autoComplete="new-password"
              aria-invalid={showError('password') !== null ? true : undefined}
              aria-describedby={showError('password') ? 'password-error' : undefined}
              className={`field__input${showError('password') ? ' field__input--error' : ''}`}
            />
            {showError('password') && (
              <p id="password-error" role="alert" className="field__error">
                {showError('password')}
              </p>
            )}
          </div>

          <div className="field">
            <label htmlFor="confirmPassword" className="field__label">Confirm Password</label>
            <input
              id="confirmPassword"
              name="confirmPassword"
              type="password"
              value={values.confirmPassword}
              onChange={handleChange}
              onBlur={handleBlur}
              placeholder="Repeat your password"
              autoComplete="new-password"
              aria-invalid={showError('confirmPassword') !== null ? true : undefined}
              aria-describedby={showError('confirmPassword') ? 'confirmPassword-error' : undefined}
              className={`field__input${showError('confirmPassword') ? ' field__input--error' : ''}`}
            />
            {showError('confirmPassword') && (
              <p id="confirmPassword-error" role="alert" className="field__error">
                {showError('confirmPassword')}
              </p>
            )}
          </div>

          {hasSubmitted && (
            <div
              role="status"
              className={`validity-badge${isValid ? ' validity-badge--valid' : ''}`}
            >
              <span className="validity-badge__dot" />
              <span className="validity-badge__text">
                {isValid ? 'All fields are valid — ready to submit' : 'Please fix the errors above'}
              </span>
            </div>
          )}

          <div className="form__actions">
            <button type="button" className="btn btn--ghost" onClick={handleReset}>
              Reset
            </button>
            <button type="submit" className="btn btn--primary">
              Create Account
            </button>
          </div>

        </form>
      </div>
    </div>
  );
}
