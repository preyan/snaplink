# Security Policy

## Supported Version

The `main` branch is the supported development line. Security fixes for older releases are evaluated case by case.

## Reporting a Vulnerability

Please do not open a public issue for suspected security vulnerabilities. Report the issue privately through GitHub Security Advisories or contact the maintainer privately with:

- a description and potential impact;
- affected component/route or configuration;
- reproduction steps or a minimal proof of concept;
- suggested remediation, if available.

Please allow reasonable time for investigation and a fix before public disclosure.

## Credential Hygiene

- Store local database credentials in .NET user-secrets.
- Use environment variables or a secret-management platform for production.
- Never commit `.env`, `.env.local`, `*.secret`, Neon configuration containing secrets, API keys, tokens, private keys, or database passwords.
- Treat a credential committed to Git as compromised and rotate it.
