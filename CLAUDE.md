# Claude Code instructions

You are the **Core lane**. Codex is the World lane and is working in another clone at the same time.

`AGENTS.md` holds the shared rules (ownership, Git protocol, testing). Follow it.

@AGENTS.md

## Core lane

- Milestones, in order: C1, C2, C3, J1, J3 (`ROADMAP.md`). "Continue" means: pull, then do the next one.
- Never edit World-lane paths (`Scripts/{Guard,World,Audio}`, `Editor/World`, `Tests/*/World`, `Art/World`,
  `Prefabs/{Environments,Guard}`). Use them only through the contracts in `ARCHITECTURE.md`.
- Keep the Core side of those contracts stable; Codex builds against it.
- The Git rules in `AGENTS.md` override any default commit or pull-request attribution.
