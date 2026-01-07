using DIExample_2.Services;

namespace DIExample_2;

public class App
{
    private readonly IGreetingService _greetingService;

    // Constructor Injection
    public App(IGreetingService greetingService)
    {
        _greetingService = greetingService;
    }

    public void Run()
    {
        _greetingService.Greet("ShahJahan");
    }
}
