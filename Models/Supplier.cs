using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Supplier")]
public partial class Supplier
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    [Column("id_address")]
    public int? IdAddress { get; set; }

    [InverseProperty("IdSupplierNavigation")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = [];

    [ForeignKey("IdAddress")]
    [InverseProperty("Suppliers")]
    public virtual Address? IdAddressNavigation { get; set; }

    public virtual ICollection<Service> Services { get; set; } = [];
}
