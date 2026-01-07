
using Microsoft.Extensions.DependencyInjection;

var services=new ServiceCollection();
services.AddTransient<IUserRepository,UserRepository>();
services.AddTransient<UserService>();

var provider =services.BuildServiceProvider();
var notification=provider.GetRequiredService<UserService>();
notification.PrintUser();
