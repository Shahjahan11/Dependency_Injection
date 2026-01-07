public class EmailService : IMessageService
{
    public void Send()
    {
        Console.WriteLine("Email send using DI");
    }
}