public class BkashPayment:IPaymentService
{
    public void Pay() => Console.WriteLine("Paid via bKash");   
}

public class CardPayment : IPaymentService
{
    public void Pay()=>Console.WriteLine("Paid via Card");
}