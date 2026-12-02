using Mediatron;
using Mediatron.Sample.Scenarios;

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

ServiceCollection services = [];

services.AddLogging(builder => builder.AddConsole());

services.AddMediatron();

ServiceProvider serviceProvider = services.BuildServiceProvider();

IMediator mediator = serviceProvider.GetRequiredService<IMediator>();


















Console.WriteLine("##### Sample Started #####\n");


using CancellationTokenSource cancellationTokenSource = new();

CancellationToken cancellationToken = cancellationTokenSource.Token;

CreateProductScenario createProductScenario = new(mediator);

UpdateProductScenario updateProductScenario = new(mediator);

DeleteProductScenario deleteProductScenario = new(mediator);

GetProductQueryScenario getProductQueryScenario = new(mediator);

CancellationTestCommandScenario cancellationTestCommandScenario = new(mediator);

CancellationTestQueryScenario cancellationTestQueryScenario = new(mediator);

SequentialExecutionScenario sequentialExecutionScenario = new(mediator);

CancellationTokenPropagationScenario cancellationTokenPropagationScenario = new(mediator);

ExceptionPropagationScenario exceptionPropagationScenario = new(mediator);



await createProductScenario.ScenarioWithoutCancellationToken();

await createProductScenario.ScenarioWithCancellationToken(cancellationToken);

await updateProductScenario.ScenarioWithoutCancellationToken(1);

await updateProductScenario.ScenarioWithCancellationToken(1, cancellationToken);

await deleteProductScenario.ScenarioWithoutCancellationToken(1);

await deleteProductScenario.ScenarioWithCancellationToken(1, cancellationToken);

await getProductQueryScenario.ExecuteAsync();

await cancellationTestCommandScenario.ExecuteAsync();

await cancellationTestQueryScenario.ExecuteAsync();

await sequentialExecutionScenario.ExecuteAsync();

await cancellationTokenPropagationScenario.ExecuteAsync();

await exceptionPropagationScenario.ExecuteAsync();


Console.WriteLine("##### Sample Complated #####\n");

