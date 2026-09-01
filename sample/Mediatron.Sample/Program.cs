using System.Reflection;

using Mediatron;
using Mediatron.Sample;
using Mediatron.Sample.Features.Products.CreateProduct;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

ServiceCollection services = new();

services.AddLogging(builder => builder.AddConsole());

services.AddMediatron(Assembly.GetExecutingAssembly());

ServiceProvider serviceProvider = services.BuildServiceProvider();

IMediator mediator = serviceProvider.GetRequiredService<IMediator>();

Console.WriteLine("--- Konsol Testi Başlıyor ---\n");

CreateProductCommand command = new("Laptop", 35000m);

int newId = await mediator.SendAsync<CreateProductCommand, int>(command);

Console.WriteLine($"\n--- İşlem Tamamlandı. Oluşan Ürün ID: {newId} ---\n");

Console.WriteLine("--- Silme İşlemi Başlıyor ---");

DeleteProductCommand deleteCommand = new(newId);

await mediator.SendAsync(deleteCommand);

Console.WriteLine("--- Silme İşlemi Tamamlandı ---");