public class Notification
{
    private readonly IMessageService _messageService;

    public Notification(IMessageService messageService)
    {
        _messageService=messageService;
    }

    public void Notify()
    {
        _messageService.Send();
    }
}