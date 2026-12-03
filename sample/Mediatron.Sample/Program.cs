using Mediatron;
using Mediatron.Sample.Application.Entities;
using Mediatron.Sample.Application.Features.Products;
using Mediatron.Sample.Application.Services;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

ServiceCollection services = [];

_ = services.AddLogging(builder => builder.AddConsole());

_ = services.AddMediatron();

_ = services.AddScoped<IProductService, ProductService>();

using ServiceProvider serviceProvider = services.BuildServiceProvider(
    new ServiceProviderOptions
    {
        ValidateScopes = true,
        ValidateOnBuild = true
    });

using IServiceScope scope = serviceProvider.CreateScope();

IMediator mediator = scope.ServiceProvider.GetRequiredService<IMediator>();

Console.WriteLine("##### Sample Started #####");

// Create product
CreateProductCommand createProductCommand = new("Laptop", 1000);

Guid createdProductId = await mediator.SendAsync(createProductCommand);

// Get product
GetProductQuery getProductQuery = new(createdProductId);

Product? product = await mediator.SendAsync(getProductQuery);

if (product is null)
{
    throw new InvalidOperationException("The created product could not be found.");
}

// Update product
UpdateProductCommand updateProductCommand = new(product);

await mediator.SendAsync(updateProductCommand);

// Delete product with cancellation
DeleteProductCommand deleteProductCommand = new(product.Id);

using CancellationTokenSource cancellationTokenSource = new();

cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(2));

CancellationToken cancellationToken = cancellationTokenSource.Token;

try
{
    await mediator.SendAsync(deleteProductCommand, cancellationToken);
}
catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
{
    Console.WriteLine("[Cancellation] DeleteProductCommand was canceled.");
}

Console.WriteLine("##### Sample Completed #####");