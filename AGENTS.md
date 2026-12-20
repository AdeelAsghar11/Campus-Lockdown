# Instructions for coding agents

Two agents build this game **at the same time, in the same folder**, on the same `main` branch.

| You are | Lane | Milestones | Your notes |
|---|---|---|---|
| Claude Code (you read `CLAUDE.md`) | **Core** | C1–C9 | `docs/lanes/core.md` |
| Codex, or any other agent | **World** | W1–W9 | `docs/lanes/world.md` |

Uncommitted changes that you did not make are **the other agent working right now**. Leave them alone.

## One milestone per request

"Continue" from the owner means: do the next milestone of your lane in `docs/ROADMAP.md`, then stop.

**1. Reconcile** (before any new work)
- Read `docs/ROADMAP.md`, `docs/ARCHITECTURE.md` ("Contracts between lanes") and both files in `docs/lanes/`.
- Run `pwsh Tools/agent.ps1 test`.
- In your own files, fix every open item the other lane addressed to you and every failure your code causes.

**2. Build** your milestone. If it needs a milestone of the other lane that is not committed yet, say so and stop.

**3. Finish**
- Update your lane file (status, changes, test results, anything the other lane must handle).
- `pwsh Tools/agent.ps1 test`
- `pwsh Tools/agent.ps1 commit <lane> "feat(<lane>): ..." <your paths>` (commits and pushes to `main`)
- Report and stop.

## File ownership

Create, edit and delete **only** your own files. A folder's `.meta` file belongs to the folder's owner.

**World lane owns** `docs/lanes/world.md` and, under `Assets/_Project/`:
`Scripts/{Guard,World,Audio}/`, `Editor/World/`, `Tests/{EditMode,PlayMode}/World/`, `Art/World/`,
`Prefabs/{Environments,Guard}/`.

**Core lane owns everything else**, including every other document, `Tools/`, the `.asmdef` files, `Packages/`
and `ProjectSettings/`. No file is edited by both lanes.

Need something changed in the other lane's files? Do not do it. Write it in your lane file under
"For the other lane" with an id (`C-1`, `W-1`). The owner of the file fixes it at its next Reconcile step and
lists the id under "Resolved"; you then delete your entry.

## Sharing the folder

The folder has one Git index, one compile and one Unity editor, so:

- **Unity:** compile, test, build and editor scripts go through `Tools/agent.ps1`. It waits while the other agent
  is using the editor. Never close or restart Unity.
- **Git:** commit and push only with `Tools/agent.ps1 commit`. It commits exactly your paths.
- **Never** run `git add`, `commit`, `stash`, `checkout`, `switch`, `reset`, `clean`, `rebase`, `pull` or
  `push` yourself, and never `git restore` a file that is not yours. They can destroy the other agent's work.
- **Keep the project compiling.** Write whole files and compile right after. Never end a turn with errors.
- Generators: World runs only `build world`, Core runs only `build core`.

**If a compile error or test failure is in the other lane's files:**
- They have uncommitted changes (`git status`): they are mid-edit. Wait two minutes and retry, a few times.
- Their files are committed and clean: add it under "For the other lane". If your own tests still run and pass,
  commit; if nothing compiles, tell the owner and stop.
- Never fix, revert or comment out their code.

**Disagreements** between the two sides of an interface: `docs/ARCHITECTURE.md` wins, and the side that differs
changes. Only Core edits that file; World asks for changes in `docs/lanes/world.md`.

## Git identity

- Author and committer: `adeelasghar11 <172918525+AdeelAsghar11@users.noreply.github.com>` (already set in this
  repository).
- **No AI author, no `Co-Authored-By` AI trailers, no generated-by signatures.**
- Never force-push, rewrite history or edit global Git configuration.

## Development rules

- Unity **6000.7.1f1**. Do not upgrade the editor or packages without asking.
- Smallest change that fully solves the task. Deferred ideas are noted, not built.
- Keep the game playable. Never remove existing functionality silently.
- Never claim a test, build or push succeeded unless you ran it.
- Do not buy assets, or upload photographs of Majid to any external service, without the owner's approval.
- The repository is public: never commit the proposal PDF, reference photographs, student numbers or credentials.

## Architecture constraints

- See `docs/ARCHITECTURE.md`. Game state lives in `RunState` (plain C#); `Game` drives it.
- New cosmetics and items are data (ScriptableObjects), not code.
- Generated content comes from editor builder scripts. Change the builder, then rebuild; do not hand-edit output.
- Input goes through the Input System package. UI is built in code with uGUI.
- Coding standards: `docs/CONTRIBUTING.md`. Add a test for new logic.

## Unity notes

- The editor must be open on this folder. If it is not, ask the owner to open it.
- Screenshots and checks: put a `.cs` snippet in your system temp folder and run
  `pwsh Tools/agent.ps1 eval <lane> <file>`.
- An unfocused editor does not advance frames in Play mode unless `Application.runInBackground` is true.
- The API port and token are in `Library/Pipeline/.unity-pipeline-port`. Never commit the token.
