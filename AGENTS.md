# Instructions for coding agents

Two agents build this game **at the same time**. Follow these rules so that you never collide.

## Which agent are you?

| You are | Lane | Milestones |
|---|---|---|
| Claude Code (you read `CLAUDE.md`) | **Core** | C1, C2, C3, J1, J3 |
| Codex, or any other agent | **World** | W1, W2, W3, W4, J2, J3 verification |

Before every task read `ROADMAP.md`, `PROGRESS.md` and `ARCHITECTURE.md` (especially "Contracts between lanes").

## Workflow

- **One milestone per request.** Implement, test, commit, push to `main`, report, stop. Start the next one only
  when the owner says "continue".
- Do the next unfinished milestone of **your lane**. If it needs the other lane and that work is not on `main`
  yet, say so and stop.
- Work only in your own clone of the repository. Never read from or write into the other agent's folder.

## File ownership

Edit, create and delete **only** inside your lane. A folder's `.meta` file belongs to the folder's owner.

**World lane owns** (all under `Assets/_Project/`):
- `Scripts/Guard/`, `Scripts/World/`, `Scripts/Audio/`
- `Editor/World/`
- `Tests/EditMode/World/`, `Tests/PlayMode/World/`
- `Art/World/`
- `Prefabs/Environments/`, `Prefabs/Guard/`

**Core lane owns everything else**, including the other `Assets/_Project` content, all `.asmdef` files,
`Packages/`, `ProjectSettings/`, `Assets/Settings/`, `.gitignore`, `.gitattributes`, `README.md`, `AGENTS.md`,
`CLAUDE.md`, `PLAN.md`, `GDD.md`, `CONTRIBUTING.md` and `BACKLOG.md`.

**Shared documents, edit only your own part:** `ROADMAP.md` (your milestone blocks), `PROGRESS.md`,
`CHANGELOG.md`, `TESTING.md`, `ASSETS.md` (under your lane's heading), `ARCHITECTURE.md` (your contracts).

Need a change in a file you do not own? Do not make it. Write the request under your lane in `PROGRESS.md`,
tell the owner, and work around it if you can.

Generators: the World lane runs only **Campus Lockdown > Build World**; the Core lane runs only
**Campus Lockdown > Rebuild All**. Each rewrites its own lane's assets and nothing else.

## Git protocol

Both agents push straight to `main`, so follow this order exactly.

1. Before starting: `git pull --rebase --autostash`
2. Stage **your own files by path**. Never `git add -A`, `git add .` or `git commit -a`: an open editor rewrites
   settings files you do not own.
3. `git commit` with `feat(core):` / `feat(world):`, `fix(...)`, `docs(...)`, `test(...)`.
4. `git pull --rebase --autostash`, then compile and run **all** tests, including the other lane's.
5. `git push`. If it is rejected, go back to step 4.
6. Verify: `git rev-parse HEAD` equals the hash from `git ls-remote origin refs/heads/main`.

- Conflict in a shared document: keep both sides. Conflict anywhere else: stop and tell the owner.
- The other lane's change breaks your compile or tests: do not edit their files; report it to the owner.
- Never force-push, rewrite history, discard another lane's work or edit global Git configuration.
- Author and committer: `adeelasghar11 <172918525+AdeelAsghar11@users.noreply.github.com>`, set in your clone:
  `git config --local user.name adeelasghar11` and `git config --local user.email 172918525+AdeelAsghar11@users.noreply.github.com`
- **No AI author, no `Co-Authored-By` AI trailers, no generated-by signatures.**
- Fresh clone: `git lfs install --local` then `git lfs pull`.

## Development rules

- Unity **6000.7.1f1**. Do not upgrade the editor or packages without asking.
- Smallest change that fully solves the task. Deferred ideas are noted, not built.
- Keep the project compiling and playable. Never remove existing functionality silently.
- Never claim a test, build or push succeeded unless you ran it.
- Do not buy assets, or upload photographs of Majid to any external service, without the owner's approval.
- The repository is public: never commit the proposal PDF, reference photographs, student numbers or credentials.

## Architecture constraints

- See `ARCHITECTURE.md`. Game state lives in `RunState` (plain C#); `Game` drives it.
- New cosmetics and items are data (ScriptableObjects), not code.
- Generated content comes from editor builder scripts. Change the builder, then rebuild; do not hand-edit output.
- Input goes through the Input System package. UI is built in code with uGUI.
- Coding standards: `CONTRIBUTING.md`.

## Testing

Run EditMode and PlayMode tests before every commit (step 4 above). Add a test for new logic. Record results under
your lane in `TESTING.md`.

## Running Unity

One editor per clone; open your clone's folder in Unity Hub.

**Editor open:** `com.unity.pipeline` serves a local HTTP API. Port and token are in your clone's
`Library/Pipeline/.unity-pipeline-port` (`POST /api/exec` with `{"argv":["script","recompile"]}`, `test run`,
`script eval`, ...). Never commit the token.
- Run tests with `test run --async-tests true` and poll `test status`; a synchronous run can be cut off by a reload.
- An unfocused editor does not advance frames in Play mode unless `Application.runInBackground` is true.

**Editor closed:** use batch mode from your clone's folder (repeat with `PlayMode`):

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.7.1f1\Editor\Unity.exe" -batchmode -projectPath . -runTests -testPlatform EditMode -testResults Temp\editmode.xml -logFile Temp\unity.log
```
