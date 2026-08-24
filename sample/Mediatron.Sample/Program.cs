using System.Reflection;
using Mediatron;
using Mediatron.Sample;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

var services = new ServiceCollection();

services.AddLogging(builder =>
{
    builder.AddConsole();
});

services.AddMediatron(Assembly.GetExecutingAssembly());

var serviceProvider = services.BuildServiceProvider();

var mediator = serviceProvider.GetRequiredService<IMediator>();

Console.WriteLine("--- Konsol Testi Başlıyor ---\n");

var command = new CreateProductCommand("Laptop", 35000m);

int newId = await mediator.SendAsync<CreateProductCommand, int>(command);

Console.WriteLine($"\n--- İşlem Tamamlandı. Oluşan Ürün ID: {newId} ---\n");

Console.WriteLine("--- Silme İşlemi Başlıyor ---");

var deleteCommand = new DeleteProductCommand(newId);

await mediator.SendAsync(deleteCommand); 

Console.WriteLine("--- Silme İşlemi Tamamlandı ---");