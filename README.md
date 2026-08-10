# Trix SDK C# Examples

A comprehensive collection of examples, use cases, and recipes for the [Trix SDK for .NET](https://github.com/trixdb/trix-sdk-csharp).

[![CI](https://github.com/trixdb/trix-sdk-csharp-examples/actions/workflows/ci.yml/badge.svg)](https://github.com/trixdb/trix-sdk-csharp-examples/actions/workflows/ci.yml)
[![.NET](https://img.shields.io/badge/.NET-8.0-blue.svg)](https://dotnet.microsoft.com/)

## Quick Start

```bash
# Clone the repository
git clone https://github.com/trixdb/trix-sdk-csharp-examples.git
cd trix-sdk-csharp-examples

# Configure your API key
cp .env.example .env
# Edit .env and add your TRIX_API_KEY

# Run an example
cd examples/00-GettingStarted
dotnet run
```

## Examples

| Example | Description |
|---------|-------------|
| [00-GettingStarted](examples/00-GettingStarted) | Basic client setup and first operations |
| [01-MemoriesBasics](examples/01-MemoriesBasics) | CRUD, bulk operations, pagination, pinning |
| [02-SearchAndRetrieval](examples/02-SearchAndRetrieval) | Semantic, full-text, hybrid search |
| [03-Relationships](examples/03-Relationships) | Memory connections and relationship strength |
| [04-SpacesMultitenancy](examples/04-SpacesMultitenancy) | Data isolation between tenants |
| [05-AgentSessions](examples/05-AgentSessions) | AI agent memory and sessions |
| [06-KnowledgeGraph](examples/06-KnowledgeGraph) | Graph traversal and path finding |
| [07-FactsAndEntities](examples/07-FactsAndEntities) | Structured knowledge extraction |
| [08-Clustering](examples/08-Clustering) | Automatic memory grouping |
| [09-Webhooks](examples/09-Webhooks) | Real-time event notifications |
| [10-AdvancedPatterns](examples/10-AdvancedPatterns) | Production patterns and best practices |
| [11-PipelinePresets](examples/11-PipelinePresets) | 3-tier pipeline preset resolver (caller > space > account) |
| [13-FilesAndMedia](examples/13-FilesAndMedia) | Image & audio multipart upload and binary download |
| [14-IdempotencyAndHeaders](examples/14-IdempotencyAndHeaders) | Custom headers, a custom HTTP handler, and idempotency keys |
| [15-RequestIdsAndErrors](examples/15-RequestIdsAndErrors) | Typed exception hierarchy and surfacing `RequestId` |

## Use Cases

| Use Case | Description |
|----------|-------------|
| [PersonalKnowledgeBase](use-cases/PersonalKnowledgeBase) | Personal note management with semantic search |
| [AiAgentMemory](use-cases/AiAgentMemory) | Long-term memory for AI agents |
| [ResearchAssistant](use-cases/ResearchAssistant) | Research ingestion with fact extraction |
| [ChatBot](use-cases/ChatBot) | Conversational AI with persistent memory |

## Recipes

Production-ready code patterns:

- [ErrorHandling.cs](recipes/ErrorHandling.cs) - Exception handling and graceful degradation
- [Pagination.cs](recipes/Pagination.cs) - Efficient large dataset iteration
- [RetryStrategies.cs](recipes/RetryStrategies.cs) - Exponential backoff and circuit breakers
- [TestingMockPatterns.cs](recipes/TestingMockPatterns.cs) - WireMock-based testing

## Requirements

- .NET 8.0 or later
- A Trix API key ([Get one here](https://trixdb.com))

## Project Structure

```
trix-sdk-csharp-examples/
├── examples/              # Step-by-step tutorials
├── use-cases/             # Complete application scenarios
├── recipes/               # Reusable code patterns
├── TrixExamples.Tests/    # Test suite with WireMock
├── .github/workflows/     # CI/CD pipelines
└── Directory.Build.props  # Shared build configuration
```

## Running Tests

```bash
# Run all tests
dotnet test

# Run smoke tests only
dotnet test --filter "Category=Smoke"

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"
```

## SDK Reference

These examples build against a local checkout of the
[`trix-sdk-csharp`](https://github.com/trixdb/trix-sdk-csharp) SDK via a sibling
`ProjectReference` in `Directory.Build.props`, not a published NuGet package.
Check out `trix-sdk-csharp` as a sibling directory next to this repository so
the reference target `../trix-sdk-csharp/src/Trix/Trix.csproj` resolves:

```
parent-directory/
├── trix-sdk-csharp/           # SDK source (ProjectReference target)
└── trix-sdk-csharp-examples/  # this repo
```

To build against a different SDK revision, check out that revision in the
sibling `trix-sdk-csharp` directory.

## Contributing

1. Fork the repository
2. Create a feature branch
3. Make your changes
4. Run tests: `dotnet test`
5. Submit a pull request

## License

MIT License - see [LICENSE](LICENSE) for details.

