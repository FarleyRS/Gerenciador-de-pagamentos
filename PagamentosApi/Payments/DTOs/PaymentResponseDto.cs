public class PaymentResponseDto
{
    public int Id { get; set; }
    public int CustomerId { get; set; }
    public long Amount { get; set; } // centavos
    public PaymentStatus Status { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? PaidDateAt { get; set; }
    public string ExternalReference { get; set; }
}