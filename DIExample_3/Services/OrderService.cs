public class OrderService
{
    private readonly IPaymentService _payment;
    public OrderService(IPaymentService payment)
    {
        _payment=payment;
    }

    public void Checkout()
    {
        _payment.Pay();
    }

}