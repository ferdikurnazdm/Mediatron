# Changelog

All notable changes to this project will be documented in this file.

## [Unreleased]

## [3.0.0] - 2026-12-03

## Added
- Fully source-generated mediator architecture powered by Roslyn's IIncrementalGenerator.
- Strongly typed IMediator and Mediator implementations generated at compile time.
- Strongly typed SendAsync() methods for requests with and without response values.
- Strongly typed PublishAsync() methods for notifications.
- Support for public nested request and notification types.
- Support for public and internal handler implementations.
- Compile-time request handler discovery, matching, and uniqueness validation.
- Compile-time notification handler discovery and registration.
- Sequential notification publishing with zero, one, or multiple handlers.
- Dedicated PipelineExecutor for runtime pipeline execution.
- Compile-time discovery and automatic registration of open and closed generic pipeline behaviors.
- Support for constrained generic pipeline behaviors.
- Deterministic pipeline execution based on dependency injection registration order.
- Runtime validation for missing or multiple request handlers.
- New compile-time diagnostics (MED007–MED012) for invalid handler configurations and unsupported notification and pipeline behavior declarations.
- Comprehensive unit, integration, runtime, cross-assembly, and incremental generator tests.

## Changed
- Breaking Change: Replaced the previous runtime-based mediator architecture with source-generated mediator implementations.
- Breaking Change: Replaced assembly-based AddMediatron(Assembly) registration with the generated parameterless AddMediatron() extension method.
- Breaking Change: Replaced generic dispatch methods and generated extensions with strongly typed mediator instance methods.
- Breaking Change: Unsupported request and notification declarations now produce compile-time errors instead of informational diagnostics or warnings.
- Moved request, notification, and pipeline behavior discovery to compile time.
- Introduced automatic scoped dependency injection registrations for the mediator, handlers, and pipeline behaviors.
- Preserved direct handler dispatch when no pipeline behaviors are discovered.
- Preserved existing request, notification, pipeline behavior, and request handler delegate contracts.
- Separated request, notification, and pipeline behavior discovery into independent incremental generation pipelines.
- Introduced compact, deterministic generated source hint names with SHA-256-based collision protection.
- Improved incremental generation efficiency, code quality, readability, and maintainability.
- Refactored the sample application to demonstrate request mediation, notification publishing, validation, performance measurement, and cancellation through a product CRUD workflow.
- Updated public API declarations and analyzer release tracking records.
- Simplified the README and moved detailed documentation to the GitHub Wiki.

## Fixed
- Resolved case-insensitive naming conflicts between generated source files.
- Resolved Visual Studio navigation issues affecting generated notification documents.
- Improved handling of duplicate handler registrations.
- Improved compatibility with nested types and complex response types.
- Resolved reported SonarQube code quality issues.

## Removed
- Runtime assembly scanning for mediator component discovery.
- Reflection-based mediator dispatch.
- Previous generic runtime dispatch methods.
- Previous assembly-specific generated extension classes.
- Runtime registration methods requiring assembly arguments.
- Obsolete diagnostic rule MED005, as nested request types are now supported.
- Obsolete implementations, redundant code, and temporary development artifacts.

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
[3.0.0]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v3.0.0
[2.0.0]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v2.0.0
[1.1.1]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v1.1.1
[1.0.1]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v1.0.1
[1.0.0]: https://github.com/ferdikurnazdm/Mediatron/releases/tag/v1.0.0