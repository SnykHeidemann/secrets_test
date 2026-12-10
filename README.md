# SecretsTest – Snyk secrets detection test project

All credentials here are **fake**, generated for testing. Do not use them anywhere.

## Layout

| Path | Purpose | Expected |
|---|---|---|
| `TruePositives/CloudSecrets.cs` | AWS, Azure, GCP | Detect |
| `TruePositives/SaasTokens.cs` | GitHub, Slack, Stripe, Twilio, SendGrid, Mailgun, NPM | Detect |
| `TruePositives/GenericSecrets.cs` | Passwords, DB URIs, JWT, RSA key, hardcoded headers | Detect |
| `appsettings.json`, `.env`, `web.config` | Secrets in config (top part) | Detect |
| `FalsePositives/LookalikeValues.cs` | GUIDs, hashes, public keys, doc examples, vault refs | Do NOT detect |
| `FalsePositives/SafePatterns.cs` | Placeholders, regexes, test fixtures, env reads | Do NOT detect |

Placeholder sections at the bottom of `appsettings.json`, `.env` and `web.config` are also expected negatives.

## Run the scan

```bash
snyk auth
snyk code test --json-file-output=results.json   # requires Snyk Code enabled in the org
snyk code test --severity-threshold=low
```

Then compare findings against the `[TP]` / `[FP]` tags in the source.

## Notes

- Snyk Code reports hardcoded secrets as rules such as `HardcodedCredential` / `HardcodedNonCryptoSecret`. Coverage varies by vendor pattern and by file type (config files may be handled differently than `.cs`).
- Pushing this to GitHub may trigger push protection (some fake tokens match real formats). Keep it local or use a private repo with protection off.
- Add your own cases by copying the `[TP]` / `[FP]` convention.
- Results scorecard: count TPs detected / total TPs (recall), and FPs flagged / total FPs.
