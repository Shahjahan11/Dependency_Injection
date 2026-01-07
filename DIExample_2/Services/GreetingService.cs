namespace DIExample_2.Services;

public class GreetingService : IGreetingService
{
    public void Greet(string name)
    {
        Console.WriteLine($"Hello, {name}! Dependency Injection works 🎉");
    }
}
