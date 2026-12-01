# Changelog

All notable changes to this project will be documented in this file.

## [Unreleased]

## [2.0.0] - 2026-12-01

## Added

- Added Mediatron.SourceGenerators using Roslyn's IIncrementalGenerator for compile-time source generation.

- Added strongly typed SendAsync extension methods, eliminating the need to explicitly specify request and response generic type arguments.

- Added automatic request and response type discovery at compile time without additional runtime reflection, caching, or dynamic dispatch.

- Added cross-assembly support for generated extension methods, enabling seamless integration with Clean Architecture and multi-project solutions.

- Added assembly-specific extension class naming to prevent naming collisions between assemblies with distinct names.

- Added support for nullable, array, and complex generic response types.

- Added compile-time diagnostics (MED001–MED006) for unsupported request definitions and conflicting request interfaces.

- Added analyzer release tracking for diagnostic rules.

- Added comprehensive unit tests covering request discovery, source generation, incremental generation, diagnostics, and cross-assembly compatibility.

## Changed

- Breaking Change: Changed IRequest<TResponse> to inherit directly from IBaseRequest instead of IRequest, separating response-based and non-response-based request contracts.

- Integrated Mediatron.SourceGenerators into the existing Mediatron NuGet package, eliminating the need for a separate package installation.

- Improved SendAsync usability while preserving the existing strongly typed generic API.

- Restructured the sample application into separate Application and Console projects to demonstrate Clean Architecture integration.

- Migrated test execution to Microsoft.Testing.Platform for .NET 10 SDK compatibility.

- Improved code readability, maintainability, and separation of concerns across source generator components.

## Fixed

- Fixed potential overload resolution conflicts between response-based and non-response-based requests.

- Fixed duplicate extension method generation for partial request declarations.

- Fixed potential naming collisions between generated extension classes in different assemblies.

- Fixed pipeline continuation in the sample application's validation behavior.

## [1.1.1] - 2026-09-29

## Added

- Added compiled documentation snippets for core Mediatron usage.
- Added PublicAPI shipped/unshipped tracking.
- Added .NET 8 support alongside .NET 10.
- project website **Docs** tab returned to github wiki page.

## Removed

- Removed version tag from nuget configurations from **`Mediatron.csproj`** .

## Changed

- Completed missing XML documentation across public APIs.
- Improved NuGet and project documentation structure.
- edited **`nuget.yml`** file.

## [1.0.1] - 2026-08-24

### Fixed

- fixed nuget package id problem.

## [1.0.0] - 2026-08-24

### Added

- prepared and published project.




[unreleased]: https://github.com/ferdikurnazdm/Mediatron/
[2.0.0]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v2.0.0
[1.1.1]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v1.1.1
[1.0.1]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v1.0.1
[1.0.0]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v1.0.0