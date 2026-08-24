using System;
using System.Reflection;

using Microsoft.Extensions.DependencyInjection;

namespace Mediatron;

/// <summary>
/// Provides extension methods for setting up Meditron services in an <see cref="IServiceCollection"/>.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers Meditron core services, request handlers, and notification handlers from the specified assemblies.
    /// </summary>
    /// <param name="services">The service collection to add services to.</param>
    /// <param name="assemblies">The assemblies to scan for handlers.</param>
    /// <returns>The same service collection so that multiple calls can be chained.</returns>
    public static IServiceCollection AddMediatron(this IServiceCollection services, Assembly assembly)
    {
        services.AddScoped<IMediator, Mediator>();

        RegisterRequestHandlers(services, assembly);

        RegisterNotificationHandlers(services, assembly);
        
        RegisterPipelineBehaviors(services, assembly);

        return services;
    }




    private static void RegisterRequestHandlers(IServiceCollection services, Assembly assembly)
    {
        var handlerDefinitions = new[]
        {
            typeof(IRequestHandler<>),
            typeof(IRequestHandler<,>)
        };

        var implementationTypes = assembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !type.IsGenericTypeDefinition);

        foreach (var implementationType in implementationTypes)
        {
            var handlerInterfaces = implementationType
                .GetInterfaces()
                .Where(@interface =>
                    @interface.IsGenericType &&
                    handlerDefinitions.Contains(
                        @interface.GetGenericTypeDefinition()));

            foreach (var serviceType in handlerInterfaces)
            {
                services.AddScoped(serviceType, implementationType);
            }
        }
    }

    private static void RegisterNotificationHandlers(IServiceCollection services, Assembly assembly)
    {
        var notificationDefinitions = new[]
        {
            typeof(INotificationHandler<>)
        };

        var implementationTypes = assembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract &&
                !type.IsGenericTypeDefinition); // Notification'lar da normal sınıftır

        foreach (var implementationType in implementationTypes)
        {
            var notificationInterfaces = implementationType
                .GetInterfaces()
                .Where(@interface =>
                    @interface.IsGenericType &&
                    notificationDefinitions.Contains(
                        @interface.GetGenericTypeDefinition()));

            foreach (var serviceType in notificationInterfaces)
            {
                services.AddScoped(serviceType, implementationType);
            }
        }
    }

    private static void RegisterPipelineBehaviors(IServiceCollection services, Assembly assembly)
    {
        var behaviorDefinitions = new[]
        {
            typeof(IPipelineBehavior<>),
            typeof(IPipelineBehavior<,>)
        };

        var implementationTypes = assembly
            .GetTypes()
            .Where(type =>
                type.IsClass &&
                !type.IsAbstract);

        foreach (var implementationType in implementationTypes)
        {
            var behaviorInterfaces = implementationType
                .GetInterfaces()
                .Where(@interface =>
                    @interface.IsGenericType &&
                    behaviorDefinitions.Contains(
                        @interface.GetGenericTypeDefinition()));

            foreach (var behaviorInterface in behaviorInterfaces)
            {
                if (implementationType.IsGenericTypeDefinition)
                {
                    services.AddScoped(
                        behaviorInterface.GetGenericTypeDefinition(), 
                        implementationType);
                }
                else
                {
                    services.AddScoped(
                        behaviorInterface, 
                        implementationType);
                }
            }
        }
    }
}
