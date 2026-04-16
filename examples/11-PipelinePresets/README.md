# Pipeline Presets

Named, reusable bundles of retrieval/generation/ingestion knobs that configure
every pipeline-aware endpoint in Trix (chat, search, memories, graph,
hierarchy, agent/consolidate, and more).

## Goal

Walk through the 3-tier resolver (`caller > space > account > none`) using
the C# SDK's `Agent.ResolvePipelineAsync` helper (ADR-109a tick 79).

## The 3-tier resolver

```
caller > space > account > none (server fallback)
```

- **caller** — explicit `pipeline=<name>` on the request
- **space** — default stored on the target space
- **account** — default stored on the caller's account
- **none** — no preset applied; server uses its built-in hybrid retrieval

## Prerequisites

- .NET 8.0 or later
- `TRIX_API_KEY` env var set

## Run

```bash
cd examples/11-PipelinePresets && dotnet run
```

## What to read next

- [`/docs/pipelines`](https://trixdb.com/docs/pipelines) — user-facing docs
- ADR-111: pipeline preset schema + registry
- ADR-109a: 3-tier resolver + account/space defaults
- ADR-112: ingestion namespace (mega_summary, scoped_fact, etc.)
