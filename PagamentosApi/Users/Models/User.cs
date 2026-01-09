using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace PagamentosApi.Models;

[Table("users")]
public class User
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [StringLength(100)]
    public string UserName { get; set; }

    [StringLength(200)]
    public string Email { get; set; }

    [JsonIgnore]
    [Required]
    public string PasswordHash { get; set; } 

    public bool Active { get; set; } = true;
}

