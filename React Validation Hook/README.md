# React Validation Hook

A reusable custom React hook for form validation, built with Vite + React + TypeScript.

---

## Setup

```bash
npm install
npm run dev
```

Open `http://localhost:5173` in your browser.

---

## Project Overview

The application demonstrates a generic `useFormValidation` hook that manages form state, runs composable validation rules, and returns everything a component needs to render a validated form.

### File Structure

```
src/
  main.tsx                     # React entry point
  App.tsx                      # Demo form (name, email, password, confirmPassword)
  app.css                      # UI styles
  hooks/
    useFormValidation.ts       # Generic validation hook
  validation/
    validators.ts              # Composable validator functions
  types/
    form.ts                    # TypeScript types & interfaces
```

### Available Validators

| Validator | Description |
|---|---|
| `required()` | Fails on empty/whitespace-only values |
| `minLength(n)` | Fails when trimmed length < n |
| `minLengthStrict(n)` | Like minLength but does not trim — use for passwords |
| `emailFormat()` | Validates email structure; skips empty values |
| `matches(field)` | Cross-field: fails when value differs from another field |

---

## Assumptions

- All form values are strings (standard for HTML inputs).
- Cross-field validation is demonstrated via `matches('password')` on the confirmPassword field.
- No external form library is used.
- No backend/API integration.
