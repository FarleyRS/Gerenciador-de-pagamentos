using System.Text;
using Microsoft.EntityFrameworkCore;
using PagamentosApi.Data;
using PagamentosApi.Models;

public class InvoiceService
{
    private readonly AppDbContext _context;
    private readonly PaymentService _paymentService;
    private readonly NFeXmlBuilder _xmlBuilder;

    public InvoiceService(AppDbContext context, PaymentService paymentService)
    {
        _context = context;
        _paymentService = paymentService;
        _xmlBuilder = new NFeXmlBuilder();
    }

    public async Task<Invoice> EmitAsync(int paymentId)
    {
        var payment = await _paymentService.GetByIdAsync(paymentId);

        if (payment == null)
            throw new Exception("Pagamento não encontrado.");

        if (payment.Status != PaymentStatus.Paid)
            throw new Exception("Somente pagamentos confirmados podem gerar nota.");

        var customer = await _context.Customers.FirstOrDefaultAsync(x => x.Id == payment.CustomerId);

        if (customer == null)
            throw new Exception("Cliente não encontrado.");

        // GERAR CAMPOS OBRIGATÓRIOS
        string accessKey = FakeAccessKeyGenerator.Generate();
        string number = InvoiceNumberGenerator.Generate();
        int series = InvoiceSeriesGenerator.GetSeries();
        string protocol = FakeProtocolGenerator.Generate();

        // GERAR XML FAKE
        string xml = GenerateFakeXml(payment, customer, accessKey, number, series, protocol);

        // Cria DANFE fake (somente URL simulada)
        string danfeUrl = $"https://minhaapi.com/nfe/danfe/{accessKey}";

        var invoice = new Invoice
        {
            PaymentId = payment.Id,
            CustomerId = customer.Id,
            AccessKey = accessKey,
            Number = number,
            Series = series,
            Model = 55,
            Protocol = protocol,
            Status = InvoiceStatus.Authorized,
            XmlAuthorized = xml,
            XmlCancel = string.Empty,
            DanfeUrl = danfeUrl,
            Amount = payment.Amount / 100m,
            CreatedAt = DateTime.UtcNow,
            AuthorizedAt = DateTime.UtcNow,
            Description = "NF-e gerada automaticamente (SIMULADA)",
            Payment = payment,
            Customer = customer
        };

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return invoice;
    }
    private string GenerateFakeXml(Payment payment, Customer customer,
                                   string accessKey, string number, int series, string protocol)
    {
        return $@"
            <NFeFake>
            <infNFe>
                    <accessKey>{accessKey}</accessKey>
                    <number>{number}</number>
                    <series>{series}</series>
                    <protocol>{protocol}</protocol>
                    <value>{payment.Amount / 100m}</value>

                    <payment>
                        <id>{payment.Id}</id>
                        <method>{payment.Method}</method>
                        <date>{DateTime.UtcNow:yyyy-MM-dd HH:mm:ss}</date>
                    </payment>

                    <customer>
                        <id>{customer.Id}</id>
                        <name>{customer.Name}</name>
                        <document>{customer.Cnpj}</document>
                    </customer>

                    <status>Authorized</status>
            </infNFe>
            </NFeFake>";
    }

    public async Task<Invoice> GenerateInvoiceAsync(int paymentId)
    {
        var payment = await _context.Payments.FindAsync(paymentId);
        var customer = await _context.Customers.FindAsync(payment.CustomerId);

        var invoice = new Invoice
        {
            CustomerId = customer.Id,
            PaymentId = payment.Id,
            Amount = payment.Amount,
            Description = "Pagamento " + payment.Id,
            CreatedAt = DateTime.Now,
            Number = new Random().Next(1, 999999).ToString(),
            Series = 1
        };

        invoice.AccessKey = Guid.NewGuid().ToString("N")[..44];
        invoice.Protocol = Guid.NewGuid().ToString("N")[..15];

        var xml = _xmlBuilder.BuildNFeXml(invoice, payment, customer);
        invoice.XmlAuthorized = xml.ToString();
        invoice.Status = InvoiceStatus.Authorized;
        invoice.AuthorizedAt = DateTime.Now;

        _context.Invoices.Add(invoice);
        await _context.SaveChangesAsync();

        return invoice;
    }
}
