using System;

namespace Mediatron;

/// <summary>
/// Represents a marker interface for a request that does not return a value (void/Task).
/// </summary>
public interface IRequest : IBaseRequest { }

/// <summary>
/// Represents a marker interface for a request that returns a response of type <typeparamref name="TResponse"/>.
/// </summary>
/// <typeparam name="TResponse">The type of response returned by handling this request.</typeparam>
public interface IRequest<TResponse> : IBaseRequest { }