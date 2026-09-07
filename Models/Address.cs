using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Address")]
public partial class Address
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("street")]
    [StringLength(50)]
    public string? Street { get; set; }

    [Column("id_city")]
    public int? IdCity { get; set; }

    [ForeignKey("IdCity")]
    [InverseProperty("Addresses")]
    public virtual City? IdCityNavigation { get; set; }

    [InverseProperty("IdAddressNavigation")]
    public virtual ICollection<Producer> Producers { get; set; } = new List<Producer>();

    [InverseProperty("IdAddressNavigation")]
    public virtual ICollection<Supplier> Suppliers { get; set; } = new List<Supplier>();
}
