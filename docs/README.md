# OpenTrack documentation

**The three guides** (KE4CON Engineering Standard layout — `standards/DOCUMENTATION.md`):

- **[published/](published/)** — the finished guides as Word (.docx) and printable PDF:
  Installation Guide, User Manual, Programming Guide. Generated — never edit by hand.
- **[installation-guide/](installation-guide/)**, **[user-manual/](user-manual/)**,
  **[programming-guide/](programming-guide/)** — each guide's source: `chapters/*.json` (the source of
  truth), its `build.py`, and the generated Markdown copy.
- **[docs_generators/](docs_generators/)** — the house style (`style.py`) and the PDF maker
  (`make_pdf.py` + `word_pdf.ps1`, standard templates).
- **`build_all.py`** — rebuilds everything: `python docs/build_all.py` (`--no-pdf` skips the PDFs;
  `--check` is the CI drift guard). Final PDFs are built on Windows with Word (Segoe UI is a Windows font).
- **`build_reader.py`** + `reader.json` — the web manual, built and published to
  https://ke4con.github.io/OpenTrack/ by `.github/workflows/pages.yml` on every push to `main`.
- **[CHANGELOG.md](CHANGELOG.md)** — what changed, newest first (hand-written).

Other docs are grouped by purpose:

- **[guides/](guides/)** — operator & user how-to guides:
  - [DEPLOYMENT.md](guides/DEPLOYMENT.md) — install, HTTPS, first admin, backups
  - [DOCKER.md](guides/DOCKER.md) — run in a container (Compose + volume + backups)
  - [AI_ASSIST.md](guides/AI_ASSIST.md) — optional AI assist (providers, keys, local models, hardware)
  - [MANTISBT_IMPORT.md](guides/MANTISBT_IMPORT.md) — migrate from MantisBT
  - [PUBLIC_TICKETS.md](guides/PUBLIC_TICKETS.md) — public trouble-ticket intake
  - [TABLET_AND_NETWORK_ACCESS.md](guides/TABLET_AND_NETWORK_ACCESS.md) — tablets & LAN access
- **[planning/](planning/)** — roadmaps & plans:
  - [V2_ROADMAP.md](planning/V2_ROADMAP.md) — the next-round backlog
  - [OpenTrack_Deployment_Plan.md](planning/OpenTrack_Deployment_Plan.md)
- **[outreach/](outreach/)** — positioning & listing material:
  - [PRODUCT_LISTING.md](outreach/PRODUCT_LISTING.md) — how to describe/sell it
  - [OPENTRACK_VS_MANTISBT.md](outreach/OPENTRACK_VS_MANTISBT.md) — comparison
- **[reference/](reference/)** — background reference:
  - OpenTrack_BugTracker_Report.pdf — the original research report / feature inventory
- **[internal/](internal/)** — internal notes (audits, working docs)
