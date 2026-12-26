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

    // Один-до-багатьох: постачальник має багато поставок
    [InverseProperty("IdSupplierNavigation")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = [];

    // Багато-до-багатьох з послугами
    public virtual ICollection<Service> Services { get; set; } = [];

    // Багато-до-багатьох з адресами
    public virtual ICollection<Address> Addresses { get; set; } = [];
}
