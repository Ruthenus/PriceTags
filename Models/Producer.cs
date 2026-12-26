using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Producer")]
public partial class Producer
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    [InverseProperty("IdProducerNavigation")]
    public virtual ICollection<Product> Products { get; set; } = [];

    public virtual ICollection<Certificate> Certificates { get; set; } = [];

    public virtual ICollection<Address> Addresses { get; set; } = [];
}
