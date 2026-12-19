# OpenTrack — Change Log

A running list of changes, newest first, so you can see at a glance what was done and when. Each entry
notes the pull request (PR) it landed in, so it can always be traced back in the git history.
(KE4CON Engineering Standard — `standards/AUDIT-TRAIL.md`, §1.)

---

## 2026-12-19 — Engineering foundation

- Sync 1.4.1 to 1.5.0. Align Codex and Claude with the Full tier. Record review gaps and the proposed recovery exercise in the findings ledger. No runtime changes.

## 2026-12-14

- **Engineering Standard 1.4.1 (PR #44).** Updated the shared rules from 1.4.0. Before proposing a change, check prior decisions, corrections and commitments. Explain what changed and keep the approved choice until the owner agrees to a replacement.

## 2026-12-12

### A Help section in the menu, and an About page (PR #43)

- **Help** now appears at the bottom of the left menu for everyone, signed in or not, with three entries:
  **User Manual (online)** (this manual on the web, always current), **What's new** (this change log) and
  **About OpenTrack** (version, copyright, license and a link to the source code).
- The name at the top of the menu now reads **OpenTrack** instead of "OpenTrack.Web".
- A new automatic test fails the build if any Help entry goes missing or moves out of order.

### The manuals as PDFs and on the web (PR #42)

- **PDFs:** the Installation Guide, User Manual and Programming Guide are now published as printable PDFs
  beside the Word files, with real page numbers on the Contents page. All the finished guides are now in
  `docs/published/`.
- **On the web:** once switched on, the three guides and this change log are published as one web page at
  https://ke4con.github.io/OpenTrack/, readable on a computer, phone or tablet and rebuilt on every change.
- **One command rebuilds every guide** (`python docs/build_all.py`), and every proposed change is now also
  checked to make sure the guides were rebuilt from their source.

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
