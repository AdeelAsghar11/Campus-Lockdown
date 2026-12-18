# Progress log

Each lane edits only its own section.

## Shared history
- 2026-12-19 · M0: environment inspected, Git configured, documentation written.
- 2026-12-19 · M1: generated humanoid Majid (shalwar kameez, waistcoat, short beard), third-person controller and
  camera, procedural idle/walk/run/reach/crouch, interaction prompt, `Sandbox` test room.
- 2026-12-19 · Roadmap split into two parallel lanes (Claude Code = Core, Codex = World).

Decisions: generated stylized humanoid and generated geometry/audio (no external assets); commits use the GitHub
noreply address; `com.unity.ai.assistant` updated to 2.23.0-pre.2 because 2.9.0-pre.2 did not compile;
`com.unity.test-framework` is a direct dependency.

## Waiting on the owner
- Reference photographs of Majid (likeness stays generic until then).
- Campus photographs, if wanted as visual reference.

## Core lane (Claude Code)

- **Next:** C1, character customization and main menu.
- **Done:** —
- **Blockers:** none.
- **Requests to World:** none.

## World lane (Codex)

- **Next:** W1, classroom and corridor.
- **Done:** —
- **Blockers:** none.
- **Requests to Core:** none.
