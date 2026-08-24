# Frequently Asked Questions

### What .NET version does Mediatron require?

Mediatron targets **.NET 10.0**.

### Do I need to register every handler by hand?

No. Calling `services.AddMediatron(assembly)` once at startup scans the given assembly and automatically registers every request handler, notification handler, and pipeline behavior it finds.

### What happens if a request has no handler?

`SendAsync` throws an `InvalidOperationException` with a message like *"No handler found for ..."*.

### What happens if a request has more than one handler?

`SendAsync` throws an `InvalidOperationException` with a message like *"Multiple handlers found for ..."*. Each request must have exactly one handler.

### What happens if a notification has no handlers?

Nothing goes wrong — `PublishAsync` simply completes without doing anything. Unlike requests, notifications are allowed to have zero handlers.

### Can a notification have more than one handler?

Yes. That's the whole point of notifications — every registered handler for that notification type will run when it is published.

### What is the difference between a request and a notification?

- A **request** is something you ask to be done, expecting exactly one handler to do it (optionally returning a result).
- A **notification** is an announcement that something already happened, and any number of handlers may react to it.

### How do I add logging or validation to my handlers?

Use a **pipeline behavior**. See [Pipeline Behaviors](pipeline-behaviors.md) for examples.

### Where can I see a complete, runnable example?

The repository includes a console sample project at `sample/Mediatron.Sample` demonstrating commands, events, and a logging behavior together. Run it with `dotnet run` from that folder.

### Where can I report a bug or ask a question?

Please open an issue on the [GitHub repository](https://github.com/ferdikurnazdm/Mediatron/issues).
