using System;

using Mediatron;

namespace Snippets.Docs;

public sealed record AddLogCommand(int Id) : IRequest;

public sealed record GetLogQuery(int Id) : IRequest<string>;