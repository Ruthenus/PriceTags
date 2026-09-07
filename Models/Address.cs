using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations?view=net-10.0
// https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.schema?view=net-10.0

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
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/mapping-attributes#inversepropertyattribute
    // https://stackoverflow.com/questions/40480601/what-is-difference-between-inverse-property-and-foreign-key-in-entity-framework

    [InverseProperty("IdAddressNavigation")]
    public virtual ICollection<Producer> Producers { get; set; } = [];

    [InverseProperty("IdAddressNavigation")]
    public virtual ICollection<Supplier> Suppliers { get; set; } = [];
}
