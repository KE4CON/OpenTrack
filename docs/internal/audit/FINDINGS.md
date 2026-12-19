# OpenTrack — Findings Ledger

Every audit and test session, newest first, and what happened to each finding.
(KE4CON Engineering Standard — `standards/QA.md` and `standards/AUDIT-TRAIL.md`, §2.)

Status: ☑ fixed (name the regression test) · ◐ partial · ☐ open · ⏸ won't-fix (give the reason).

## Adoption audit — KE4CON Engineering Standard v1.5.0 (2026-12-19)

Reviewed 883ea88c6c against Engineering-Standards 6dca62e482 (Full). Confirmed the Claude import, version workflow, Git attributes, ignore file and change log. Updated the local copy from 1.4.1. This review covers repository setup. Product behavior remains unverified.

- ☐ Principles and audit trail. Record an independent source, relevant decision and observed result for the scenario below.
- ☐ Documentation. Run the existing rebuild and drift check. Check recovery steps against the current guide.
- ☐ QA and workflow. Confirm all three platform jobs on this revision.
- ☐ Distribution. Verify release evidence for applicable targets, including signing where required. Record any inapplicable gates with reasons.
- ☐ .NET. Check framework and package pins, cancellation and UI dispatch against STACK-DOTNET.md for applicable code.
- ☐ P17. Interrupt an issue edit during a connection loss. Restore the draft and check for duplicate issues or lost comments. Record first use, repeat use and recovery by supported platform, including elapsed time, errors, prompts and help needed.

## Audit hooks — fill in once, keep current

| Hook | This project |
|---|---|
| **Languages / stack** | |
| **Build command** | |
| **Test command** | |
| **Coverage command** | |
| **Static analysis / lint** | |
| **Run / launch the app** | |
| **Input-parsing surfaces** (fuzz targets, M3) | |
| **Reference oracle** (M2) | |
| **Concurrency hot spots** (M5) | |
| **Security-sensitive surfaces** (M6) | |
| **Real-world side effects** (P8) | |
| **Canonical spec / docs to check against** (M9) | |
| **Known-latent list** | see CLAUDE.md "Unverified on hardware" |

---

## Candidates for the standard

Lessons from this project that may belong in the KE4CON Engineering Standard for every project
(ADOPTION.md, "How the standard grows"). One line each: the rule or method, the evidence, and why it is
general. Mark ☑ with the standard's version once promoted.

- ☐ <rule or method> — evidence: <session / incident> — general because: <reason>.

---

## Sessions

### 2026-12-14 — Engineering Standard 1.4.1 (PR #44)

Compared the 1.4.0 copy at `3c8f265` with the shared standard. Checked the 12 generated files against `sync_standard.py` output from Engineering-Standards commit `5cca288`. This check covers the standards files only. Application behavior was outside its scope.

### YYYY-MM-DD — <Method(s), e.g. M1 Multi-Lens + M3 Fuzz> (<who / where / which hardware>)
Scope: <what was covered — and any cap on it>.
- ☑ <finding> — fixed in PR #N. Test: <TestClass.TestName>.
- ☐ <finding> — open: <why deferred>.

---

## Sessions

### 2026-12-12 — Pass 2 step 3: Help menu (DOCUMENTATION "Manuals on the web", QA)
Scope: the web app (`src/OpenTrack.Web`). Not covered: the .NET MAUI desktop shell (`src/OpenTrack.Desktop`),
which is not built here or in CI.
- ☑ No Help menu, no About page, no version or license shown in the program (the AGPL also expects network
  users to be offered the source). — Help section at the end of the left navigation (outside every sign-in
  check): User Manual (online), What's new, About OpenTrack; `/about` page; `OpenTrack.Core.AppInfo` holds
  the addresses, copyright, license notice and version. Test: `HelpMenuTests` (5 tests).
- ☑ The menu title read "OpenTrack.Web" (project-template leftover). — Now "OpenTrack".
- ☐ The desktop shell has no Help section. Open: add it when the desktop app is next built on a machine
  with the MAUI workload (same entries, same `AppInfo`).

### 2026-12-12 — Pass 2 step 2: the documentation pipeline (M10 docs against the standard's layout)
Scope: the three guides' build, location, PDFs, drift guard and web publishing, against
`standards/DOCUMENTATION.md` and WORKFLOW §5. Not covered: the guides' content (accuracy against the
program), screenshots (step 4), the Help menu (step 3), the hand-written guides in `docs/guides/`.
- ☑ Guides written to `docs/guides/` instead of `docs/published/`; the house style lived in a root
  `docs_generators/`; the Programming Guide's builder was `guide_build.py`. — Moved to the standard layout
  (`docs/published/`, `docs/docs_generators/`, `build.py`).
- ☑ No PDFs (the standard publishes every guide as .docx and .pdf). — Each `build.py` now writes the PDF
  through the standard's `make_pdf.py` template (Word on Windows, LibreOffice elsewhere; Contents page with
  real page numbers). The PDFs in this PR were made with LibreOffice on Linux (fonts substituted); rebuild
  them on Windows with Word before a release.
- ☑ No single rebuild command and no drift guard. — `docs/build_all.py` (template); CI job "Docs regenerated
  from source" runs `--check`. Test: the CI job itself.
- ☑ Manuals not on the web. — `docs/build_reader.py` + `pages.yml` (templates), `docs/reader.json`. Owner
  step: Settings → Pages → Source: GitHub Actions.
- ☑ README stated a test count (263) that had gone stale (271 after step 1). — Replaced with a statement that
  cannot go stale (built with zero warnings and tested on three systems for every change).
- ☐ No Changelog .docx/.pdf (WORKFLOW §5 manifest lists one) — the web manual already shows the changelog;
  not built in SDS Studio either. Open: decide whether the standard still wants it.

### 2026-12-12 — Pass 2 step 1: automatic checks, security updates, zero warnings
Scope: build + test on Linux with `-warnaserror` (Release); package vulnerability audit. Not covered: the
.NET MAUI desktop app (needs the MAUI workload), Windows/macOS runs before CI, the Docker image, the docs.
- ☑ No build or test CI at all (only the standard-version check). — `.github/workflows/ci.yml`: Web, API and
  the three test projects on Windows, macOS and Linux, warnings as errors, then every test.
- ☑ **Security:** `Microsoft.Extensions.Identity.Core` 10.0.10 has GHSA-fq9x-gv3c-8fxr (high) and
  GHSA-47j5-f64q-w7xc (moderate); `Microsoft.AspNetCore.Identity.EntityFrameworkCore` 10.0.10 has the
  moderate one. Every 10.0.x up to 10.0.15 is flagged; 10.0.16 is the first without (NuGet registration data
  and `dotnet list package --vulnerable` agree; GitHub's advisory pages were not reachable here). — All
  Microsoft 10.0.10 packages moved together to 10.0.16; `SQLitePCLRaw.bundle_e_sqlite3` 2.1.12 → 2.1.14 and
  `Microsoft.OpenApi` 2.11.0 → 2.13.0 (required by them).
- ☑ No test of the loaded native SQLite version (STACK-DOTNET, CVE-2025-6965). — `NativeSqliteVersionTests`.
- ☑ Build warnings: CS8602 in `SlaPolicy.razor` (form drawn before its model could be null — now drawn only
  once it exists); BL0008 in `Automation.razor` (a form-bound property with an initializer can be reset to
  null by a form post — initializer moved to `OnParametersSetAsync`); xUnit2031 and xUnit1031 in two tests.
  Not covered by a new test: the BL0008 post-back path (no component test harness in the repo yet).
- ☐ The MAUI desktop app is not built by CI.

### 2026-12-12 — Registered under the standard 1.2.2 (Pass 1; tier: Full, provisional)
Registration only: `standards/`, the CLAUDE.md import, this ledger, the changelog and the version check. Not covered: everything else.
- ☐ Adoption audit (Pass 2): compare the project with each document in `standards/`, fill in the audit hooks above, record each gap here.
