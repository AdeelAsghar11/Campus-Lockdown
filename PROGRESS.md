# Progress log

## Current milestone
M1 is done. **Waiting for the owner to say "continue"** before starting M2 (character customization).

## Done
- 2026-12-19 · M0: environment inspected, Git configured, documentation written.
- 2026-12-19 · M1: generated humanoid Majid (shalwar kameez, waistcoat, short beard), third-person controller and
  camera, procedural idle/walk/run/reach/crouch, interaction prompt, `Sandbox` test room.

## Pending
M2–M9, see `ROADMAP.md`.

## Decisions
- Generated stylized humanoid instead of downloaded models (no licence or sign-in dependency, swappable clothing).
- Generated geometry and synthesized audio: no external assets in the MVP.
- Commits use the GitHub noreply address of the owner's account.
- The open editor is driven through `com.unity.pipeline`.
- `com.unity.ai.assistant` updated 2.9.0-pre.2 → 2.23.0-pre.2: the old release failed to compile on this editor.
- `com.unity.test-framework` added as a direct dependency.

## Blockers
None.

## Waiting on the owner
- Reference photographs of Majid (likeness stays generic until then).
- Campus photographs, if wanted as visual reference.

## Next steps
M2: cosmetic definitions, main menu, customization screen, saved appearance.
