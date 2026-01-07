using Microsoft.Extensions.DependencyInjection;

var services= new ServiceCollection();

// Registering Dependency

services.AddTransient<IMessageService,EmailService>();
services.AddTransient<Notification>();

var serviceProvider=services.BuildServiceProvider();

var notification=serviceProvider.GetRequiredService<Notification>();

notification.Notify();