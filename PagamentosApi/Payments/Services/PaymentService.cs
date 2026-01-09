using PagamentosApi.Data;
using Microsoft.EntityFrameworkCore;

public class PaymentService
{
    private readonly AppDbContext _context;

    public PaymentService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Payment> CreatePaymentAsync(CreatePaymentDto dto)
    {
        var payment = new Payment
        {
            CustomerId = dto.CustomerId,
            Amount = dto.Amount,
            Method = dto.Method,
            Status = PaymentStatus.Pending,
            DueDate = dto.DueDate
        };

        _context.Payments.Add(payment);
        await _context.SaveChangesAsync();

        return payment;
    }

    public async Task<Payment> GetByIdAsync(int id)
    {
        return await _context.Payments.FindAsync(id);
    }

    public async Task<IEnumerable<Payment>> GetAllAsync()
    {
        return await _context.Payments.ToListAsync();
    }

    public async Task<PaymentResultDto> PayAsync(int id)
    {
        var payment = await _context.Payments.FindAsync(id);

        if (payment == null)
            throw new KeyNotFoundException("Payment not found.");

        if (payment.Status == PaymentStatus.Paid)
            throw new InvalidOperationException("This payment is already paid.");

        // 1) Marca como pago
        payment.Status = PaymentStatus.Paid;
        payment.PaidDateAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // 2) Emite automaticamente uma Nota Fiscal
        var invoice = new Invoice
        {
            PaymentId = payment.Id,
            CustomerId = payment.CustomerId,
            Amount = payment.Amount,
            Description = "Nota fiscal referente ao pagamento #" + payment.Id,
            Number = Guid.NewGuid().ToString("N")[..8],
            CreatedAt = DateTime.UtcNow
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        // 3) Retorna tudo junto
        return new PaymentResultDto
        {
            Payment = payment,
            Invoice = invoice
        };
    }

}
