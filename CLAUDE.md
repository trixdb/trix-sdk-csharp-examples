# Trix SDK C# Examples

Comprehensive examples, recipes, and use cases for `trix-sdk-csharp`.

## Build & Test

```bash
dotnet build
dotnet test
```

## Directory Structure

| Directory | Description |
|-----------|-------------|
| `examples/` | Numbered tutorials (00-GettingStarted through 10-AdvancedPatterns) |
| `recipes/` | Production patterns: ErrorHandling, Pagination, RetryStrategies, TestingMockPatterns |
| `use-cases/` | End-to-end scenarios |
| `TrixExamples.Tests/` | Unit tests |

## Running an Example

```bash
cd examples/01-MemoriesBasics
dotnet run
```

Requires `TRIX_API_KEY` (and optionally `TRIX_BASE_URL`) in environment or `.env` file.
