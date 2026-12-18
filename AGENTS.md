# Instructions for coding agents

Read `PROGRESS.md` and `ROADMAP.md` before resuming work.

## Development rules

- Unity **6000.7.1f1**. Do not upgrade the editor or packages without asking.
- **One milestone per request.** Implement it, test it, commit and push it, report, then stop. Start the next one
  only when the owner says "continue".
- Keep the project compiling and playable.
- Smallest change that fully solves the task. Deferred ideas go to `BACKLOG.md`; do not build them unasked.
- Never remove existing functionality silently.
- Never claim a test, build or push succeeded unless you ran it.
- Do not buy assets, or upload photographs of Majid to any external service, without the owner's approval.
- The repository is public: never commit the proposal PDF, reference photographs, student numbers or credentials.

## Architecture constraints

- See `ARCHITECTURE.md`. Game state lives in `RunState` (plain C#); `Game` drives it.
- New cosmetics and items are data (ScriptableObjects), not code.
- Generated content comes from `Assets/_Project/Editor`. Change the builder, then rebuild; do not hand-edit output.
- Input goes through the Input System package. UI is built in code with uGUI.

## Coding standards

See `CONTRIBUTING.md`.

## Testing

Run EditMode and PlayMode tests (Test Runner window) before every commit. Add a test for new logic.
Record results in `TESTING.md`.

## Documentation

Update `ROADMAP.md`, `PROGRESS.md`, `CHANGELOG.md` and any affected document in the same commit as the change.

## Git

- Author and committer: `adeelasghar11 <172918525+AdeelAsghar11@users.noreply.github.com>` (repository-local config).
- **No AI author, no `Co-Authored-By` AI trailers, no generated-by signatures.**
- One or more commits per milestone, pushed immediately. Never force-push or rewrite history. Never edit global config.

## Driving an open editor

`com.unity.pipeline` serves a local HTTP API. Port and token are in `Library/Pipeline/.unity-pipeline-port`
(`POST /api/exec` with `{"argv":["script","recompile"]}`, `test run`, `script eval`, ...). Never commit the token.

- Run tests with `test run --async-tests true` and poll `test status`; a synchronous run can be cut off by a reload.
- An unfocused editor does not advance frames in Play mode unless `Application.runInBackground` is true.
