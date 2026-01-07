using Microsoft.Extensions.DependencyInjection;
using DIExample_2;
using DIExample_2.Services;

// 1. Service container
var services = new ServiceCollection();

// 2. Register dependencies
services.AddTransient<IGreetingService, GreetingService>();
services.AddTransient<App>();

// 3. Build provider
var serviceProvider = services.BuildServiceProvider();

// 4. Resolve & run
var app = serviceProvider.GetRequiredService<App>();
app.Run();
