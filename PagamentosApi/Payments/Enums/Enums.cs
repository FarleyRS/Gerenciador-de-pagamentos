public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Canceled
}

public enum PaymentMethod
{
    CreditCard,
    Pix,
    Boleto
}

public enum InvoiceStatus
{
    Pending = 0,        // Nota criada mas não enviada
    Processing = 1,     // Enviada à SEFAZ e aguardando retorno
    Authorized = 2,     // Autorizada
    Rejected = 3,       // Rejeitada pela SEFAZ
    Canceled = 4        // Cancelada
}
