using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PagamentosApi.Models;

public class Payment
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [ForeignKey(nameof(Customer))]
    public int CustomerId { get; set; }

    [Required]
    [Column(TypeName = "bigInt")]
    public long Amount { get; set; }

    [Required]
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

    [Required]
    public PaymentMethod Method { get; set; }   

    [Required]
    public DateTime DueDate { get; set; }

    public DateTime? PaidDateAt { get; set; }

    [MaxLength(255)]
    public string ExternalReference { get; set; } = string.Empty;

    public Customer Customer { get; set; }
}
