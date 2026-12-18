# Contributing

## Code
- One main type per file, file named after it. Namespace `CampusLockdown`.
- `PascalCase` types, methods and public fields; `camelCase` locals and private fields.
- Tunable numbers belong in `GameSettings` or an Inspector field.
- Comments explain why, not what.
- No new third-party dependency without agreement.

## Assets
- Keep `.meta` files with their assets. Text serialization stays on.
- Binary assets are tracked by Git LFS (`.gitattributes`).

## Git
- Commit messages: `feat(core):` or `feat(world):`, likewise `fix`, `chore`, `docs`, `test`, `release`.
- Commit with `Tools/agent.ps1 commit`; follow the file ownership in `AGENTS.md`.
- No AI authorship or co-author trailers. No force-push.

## Milestone done means
Implemented, acceptance met, tested, no compile errors, documents updated, committed, pushed.
