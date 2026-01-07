using System.Security.Authentication.ExtendedProtection;
using Microsoft.Extensions.DependencyInjection;

var services=new ServiceCollection();

services.AddTransient<IPaymentService,BkashPayment>();
services.AddTransient<IPaymentService,CardPayment>();

services.AddTransient<OrderService>();

var serviceProvider=services.BuildServiceProvider();

var app=serviceProvider.GetRequiredService<OrderService>();
app.Checkout();