public class CreatePaymentDto
{
    public int CustomerId { get; set; }
    public long Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime DueDate { get; set; }
}
