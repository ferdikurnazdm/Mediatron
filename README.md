# Mediatron

[![NuGet Version](https://img.shields.io/nuget/v/Mediatron.svg)](https://www.nuget.org/packages/Mediatron)
[![NuGet Downloads](https://img.shields.io/nuget/dt/Mediatron?label=Downloads)](https://www.nuget.org/packages/Mediatron)
[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![GitHub](https://img.shields.io/badge/GitHub-ferdikurnazdm%2FMediatron-black?logo=github)](https://github.com/ferdikurnazdm/Mediatron)
[![Build](https://img.shields.io/github/actions/workflow/status/ferdikurnazdm/Mediatron/nuget.yml?branch=main&label=Build)](https://github.com/ferdikurnazdm/Mediatron/actions/workflows/nuget.yml)
[![Quality Gate Status](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=alert_status)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Coverage](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=coverage)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Duplicated Lines (%)](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=duplicated_lines_density)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Lines of Code](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=ncloc)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Reliability Rating](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=reliability_rating)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Security Rating](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=security_rating)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Technical Debt](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=sqale_index)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)
[![Maintainability Rating](https://sonarcloud.io/api/project_badges/measure?project=ferdikurnazdm_Mediatron&metric=sqale_rating)](https://sonarcloud.io/summary/new_code?id=ferdikurnazdm_Mediatron)

**Mediatron** is a lightweight, strongly typed, source-generated mediator library for .NET.

It helps you separate application logic into focused request handlers, publish in-process notifications, and apply cross-cutting concerns through pipeline behaviors. Mediatron generates mediator implementations and dependency injection registrations at compile time using Roslyn incremental source generation, without runtime assembly scanning or reflection-based dispatch.

## Features

- **Strongly typed requests** — commands and queries with or without response values.
- **Notifications** — publish messages to zero, one, or multiple handlers with sequential execution.
- **Pipeline behaviors** — open and closed generic behaviors for logging, validation, performance monitoring, and other cross-cutting concerns.
- **Automatic dependency injection registration** — register discovered handlers and behaviors with a single `AddMediatron()` call.
- **Compile-time diagnostics** — detect unsupported declarations and missing or duplicate request handlers during compilation.
- **Incremental source generation** — generated `IMediator`, `SendAsync()` and `PublishAsync()` methods, with direct handler dispatch when no pipeline behaviors are discovered.
- **Cancellation support** — propagate cancellation tokens through requests, notifications, and pipeline behaviors.

## Installation

```bash
dotnet add package Mediatron
```

Targets .NET 8 and .NET 10. The source generator is included in the NuGet package; no separate generator package is required.

## Quick Start

Define a request and its handler in the project that references Mediatron:

```csharp
using System.Threading;
using System.Threading.Tasks;

using Mediatron;

namespace Example;

public sealed record GetProductNameQuery(int ProductId) : IRequest<string>;

internal sealed class GetProductNameQueryHandler
    : IRequestHandler<GetProductNameQuery, string>
{
    public Task<string> Handle(
        GetProductNameQuery request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return Task.FromResult("Laptop");
    }
}
```

Register Mediatron and send the request:

```csharp
using System;

using Example;
using Mediatron;
using Microsoft.Extensions.DependencyInjection;

ServiceCollection services = new();

_ = services.AddMediatron();

using ServiceProvider serviceProvider = services.BuildServiceProvider();
using IServiceScope scope = serviceProvider.CreateScope();

IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

string productName = await mediator.SendAsync(new GetProductNameQuery(1));

Console.WriteLine(productName);
```

No manual handler registration, assembly scanning, or generic dispatch arguments are required. The mediator API is generated from the supported message types in the compilation.

## Documentation

Visit the [Mediatron Wiki](https://github.com/ferdikurnazdm/Mediatron/wiki) for usage guides, notifications, pipeline behaviors, diagnostics, architecture, supported scenarios, limitations, and migration guidance.

- [Sample application](https://github.com/ferdikurnazdm/Mediatron/tree/main/sample)
- [Changelog](https://github.com/ferdikurnazdm/Mediatron/blob/main/CHANGELOG.md)
- [NuGet package](https://www.nuget.org/packages/Mediatron)
- [Code quality and coverage](https://sonarcloud.io/project/overview?id=ferdikurnazdm_Mediatron)

## Contributing

Contributions are welcome. See the [Contributing Guide](CONTRIBUTING.md) and [Code of Conduct](CODE_OF_CONDUCT.md).

For security vulnerabilities, please follow the [Security Policy](SECURITY.md).

## License

Mediatron is licensed under the [MIT License](LICENSE).
