# Relay Spike Playground

This directory hosts ephemeral relay scaffolds while we explore how the mediator should behave.

## Workflow

1. **Clone & Experiment** – Start with local namespaces and prototype freely. Nothing inside `Codepic.StarCitizen.Mfd.Relay/` is sacred.
2. **Capture the Signal** – When an experiment lands, document the intent in this README or a nested note so reviewers understand the insight.
3. **Promote Deliberately** – Graduate stable utilities into `src/lib/` and update the docs (see `docs/namespace-governance.md`) so future contributors inherit the playbook.
4. **Reset When Needed** – It is expected that we delete and recreate this tree multiple times as ideas evolve.

## Running the Spike

```pwsh
cd src/relay/Codepic.StarCitizen.Mfd.Relay
dotnet run
```

Use environment variables or `appsettings.Development.json` for ad-hoc configuration; do not check in secrets. When the experiment is ready for wider review, capture the configuration expectations in documentation before submitting a PR.
