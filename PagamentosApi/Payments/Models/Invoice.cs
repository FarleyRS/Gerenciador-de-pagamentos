using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PagamentosApi.Models;

public class Invoice
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(Payment))]
    public int PaymentId { get; set; }

    [Required]
    [ForeignKey(nameof(Customer))]
    public int CustomerId { get; set; }

    [Required, MaxLength(44)]
    public string AccessKey { get; set; } = string.Empty;

    [Required, MaxLength(20)]
    public string Number { get; set; } = string.Empty;

    [Required]
    public int Series { get; set; }

    [Required]
    public int Model { get; set; } = 55;

    [Required, MaxLength(25)]
    public string Protocol { get; set; } = string.Empty;

    [Required]
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Pending;

    [Column(TypeName = "text")]
    public string XmlAuthorized { get; set; } = string.Empty;

    [Column(TypeName = "text")]
    public string XmlCancel { get; set; } = string.Empty;

    [MaxLength(500)]
    public string DanfeUrl { get; set; } = string.Empty;

    [Required]
    public decimal Amount { get; set; }

    [Required]
    public DateTime CreatedAt { get; set; }

    public DateTime? AuthorizedAt { get; set; }
    public DateTime? CanceledAt { get; set; }

    [MaxLength(255)]
    public string Description { get; set; } = string.Empty;

    public Payment Payment { get; set; }
    public Customer Customer { get; set; }
}
