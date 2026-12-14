## What and why

<!-- One or two sentences: what changes, and why it is needed. -->

Closes #

Requirements: <!-- e.g. FR-ORD-03, US-14, RULE-05 -->

## How it was tested

- [ ] `dotnet test` passes locally
- [ ] New or changed business rules have unit tests
- [ ] New or changed endpoints have integration tests

## Checklist

- [ ] Targets `develop` (only release PRs target `main`)
- [ ] Schema changed → migration added and `database/data-dictionary.md` updated
- [ ] A design decision was made → ADR added in `docs/decisions/`
- [ ] `CHANGELOG.md` updated under "Unreleased"
- [ ] No secrets, no real company or customer data

## Screenshots

<!-- For UI changes only. Delete this section otherwise. -->
