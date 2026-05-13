using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace StokFlow.Models;

[Table("Customer")]
public partial class Customer
{
    [Key]
    [Column("ID")]
    public int Id { get; set; }

    [Column("CUSTOMERTITLE")]
    [StringLength(50)]
    public string? Customertitle { get; set; }

    [Column("CUSTOMERNUMBER")]
    [StringLength(50)]
    public string? Customernumber { get; set; }

    [InverseProperty("Customer")]
    public virtual ICollection<Purchase> Purchases { get; set; } = new List<Purchase>();

    [InverseProperty("Customer")]
    public virtual ICollection<Sale> Sales { get; set; } = new List<Sale>();
}
