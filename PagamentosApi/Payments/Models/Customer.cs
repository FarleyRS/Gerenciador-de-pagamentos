using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using PagamentosApi.Models.Utils;

namespace PagamentosApi.Models;

[Table("customers")]
public class Customer()
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required, StringLength(120)]
    public required string Name { get; set; }

    [Required, EmailAddress]
    public required string Email { get; set; }

    [Phone]
    public string? Phone { get; set; }

    [StringLength(11)]
    public string? Cpf { get; set; }

    [StringLength(14)]
    public string? Cnpj { get; set; }

    public int? AddressId { get; set; }

    [ForeignKey("AddressId")]
    public Address Address { get; set; }

    public bool Active { get; set; } = true;

    public DateTime Created { get; set; }

    public DateTime Updated { get; set; }
}
