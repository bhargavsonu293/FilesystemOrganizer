# SmartFileCleanup (FilesystemOrganizer)

A .NET solution for safe file cleanup with deterministic scanning and optional GitHub Copilot CLI recommendations.

## Projects

- `SmartFileCleanup.Cli`: console workflow/orchestration.
- `SmartFileCleanup.Core`: domain models, interfaces, and plan builder.
- `SmartFileCleanup.Infrastructure`: scanner, duplicate detector, rules, Copilot adapter, executor.
- `SmartFileCleanup.Tests`: unit tests.

## Workflow

1. Scan selected folder recursively.
2. Detect duplicates via file-size pre-group + SHA-256 hash.
3. Classify stale/junk candidates with rules.
4. Emit `cleanup-artifacts/scan-report.json` + `summary.md`.
5. Optionally call `copilot` CLI for recommendations.
6. Build move-only plan to `ReviewBin` and ask user approval.
7. Execute approved moves and log actions.

## Run

```bash
dotnet run --project SmartFileCleanup.Cli -- "C:\\Path\\To\\Folder" 120
```

## Safety

- v1 does not delete files.
- `MoveExecutor` ensures source remains under scan root and target remains under `ReviewBin`.
- Existing target files are not overwritten unless explicitly allowed.
