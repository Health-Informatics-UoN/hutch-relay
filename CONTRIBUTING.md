# Contributing

Thanks for your interest in contributing to Relay!

Please find general guidance on contributing in our [documentation](https://hutch.health/contributing).

## Ways to contribute

- **Bugs & feature requests** — open an [issue](https://github.com/Health-Informatics-UoN/hutch-relay/issues). Please check existing issues first to avoid duplicates.
- **New to the project?** Look for issues labelled `good first issue` or `help wanted`.
- **Bigger changes** (new API functionality, changes to task routing or queueing, authentication changes, or architectural changes) — please open an issue to discuss the approach before you start.
- **Security vulnerabilities** — do not open a public issue. Follow the process in [`SECURITY.md`](SECURITY.md) instead.

## Project structure

The repository contains the following main projects:

| Path | Description |
|---|---|
| `app/Hutch.Relay` | The Relay application |
| `lib/Hutch.Rackit` | RACKit, the .NET library for interacting with the Task API |
| `tests/Hutch.Relay.Tests` | Relay application tests |
| `tests/Hutch.Rackit.Tests` | RACKit library tests |
| `samples/RACKit/BasicTaskApi` | Sample application demonstrating RACKit |

Changes to shared functionality should consider both the Relay application and RACKit library where appropriate.

## Code style

- Follow the existing C# coding conventions and patterns in the repository.
- Respect the repository's `.editorconfig` settings.
- Enable nullable reference types and maintain appropriate nullability annotations.
- Keep changes focused and avoid introducing unnecessary dependencies.
- Add XML documentation to public APIs where appropriate.
- Ensure the solution builds without warnings or errors.

## Testing

Tests are written using xUnit and are split between the Relay application and RACKit library.

Run the complete test suite:

```bash
dotnet test Hutch.Relay.slnx
```

To run individual test projects:

```bash
dotnet test tests/Hutch.Relay.Tests/Hutch.Relay.Tests.csproj

dotnet test tests/Hutch.Rackit.Tests/Hutch.Rackit.Tests.csproj
```

New features and bug fixes should include tests at the appropriate level.

When changing task handling, queueing, API communication or authentication, ensure the relevant existing functionality continues to work.

## Pull requests

- Open your PR against `main`.
- Keep PRs focused — small, single-purpose PRs are easier to review and merge.
- Link the issue your PR addresses, where there is one.
- Provide a clear description of the changes and their intended behaviour.
- Include tests for new functionality and bug fixes.
- Ensure the solution builds and all tests pass before requesting review.
- Draft PRs are welcome if you would like early feedback on the proposed changes.

PR titles should follow [Conventional Commits](https://www.conventionalcommits.org/) where possible (e.g. `feat: ...`, `fix: ...`, `docs: ...`). This helps communicate what the changes are and supports the project's release process.

## Releases

Releases are managed through the automated release configuration in [`release.config.js`](release.config.js).

Changes merged into `main` are used to determine release versions and generate release notes.
