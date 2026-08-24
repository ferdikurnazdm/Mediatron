# API Reference

This section is generated automatically from the XML documentation comments in the Mediatron source code (`src/Mediatron`).

To generate it, run the following from the `docfx` folder:

```bash
docfx metadata docfx.json
docfx build docfx.json
```

This reads every public interface and class — such as `IMediator`, `IRequest`, `IRequestHandler<TRequest, TResponse>`, `INotification`, `INotificationHandler<TNotification>`, and `IPipelineBehavior<TRequest, TResponse>` — and turns their `///` documentation comments into browsable pages here.

If you are reading this file directly (without having run `docfx metadata` yet), open the source files in `src/Mediatron/Abstractions` and `src/Mediatron/Core` to read the same documentation comments directly in code.
