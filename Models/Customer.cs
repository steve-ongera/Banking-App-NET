using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

public class Customer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(50)]
    public string IdentificationNumber { get; set; }  // e.g. "38881818"

    [Required]
    [MaxLength(200)]
    public string FullName { get; set; }

    public ICollection<Account> Accounts { get; set; } = new List<Account>();
}
