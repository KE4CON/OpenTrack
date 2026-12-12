# OpenTrack — Change Log

A running list of changes, newest first, so you can see at a glance what was done and when. Each entry
notes the pull request (PR) it landed in, so it can always be traced back in the git history.
(KE4CON Engineering Standard — `standards/AUDIT-TRAIL.md`, §1.)

---

## 2026-12-12

### Security updates, automatic checks on every change, and no build warnings (PR #41)

- **Security:** the sign-in packages OpenTrack uses had two published security advisories (one rated high).
  They and the other Microsoft packages that go with them are updated from 10.0.10 to 10.0.16, the first
  version without them. A new test also checks that the database engine (SQLite) is a version without a
  known security problem.
- **Automatic checks:** every proposed change is now built and tested on Windows, macOS and Linux before it
  can be merged, and any compiler warning stops it.
- Four small warnings fixed, one of which could in rare cases have made the Automation rules page fail after
  deleting a rule.
- The engineering standard copy is updated to 1.3.2.

### Adopted the KE4CON Engineering Standard 1.2.2 — registration (Pass 1)

This project now follows the KE4CON Engineering Standard: a copy is in `standards/`, CLAUDE.md imports its one-page summary, and a weekly check warns when the copy falls behind. Nothing in the project's code or documents changed. The adoption audit (comparing the project with every part of the standard and fixing the gaps) follows in later pull requests; its findings go in `docs/internal/audit/FINDINGS.md`.

---

## History before the changelog

To be summarized during the adoption audit from the git history and the project's own notes.
