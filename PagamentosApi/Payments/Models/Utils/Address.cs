using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PagamentosApi.Models.Utils;

public class Address()
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [StringLength(100)]
    public string Street { get; set; }

    [StringLength(100)]
    public string City { get; set; }

    [StringLength(2)]
    public string State { get; set; }

    [StringLength(9)]
    public string ZipCode { get; set; }
}