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

    // Один-до-багатьох: виробник має багато товарів
    [InverseProperty("IdProducerNavigation")]
    public virtual ICollection<Product> Products { get; set; } = [];

    // Багато-до-багатьох з сертифікатами
    public virtual ICollection<Certificate> Certificates { get; set; } = [];

    // Багато-до-багатьох з адресами
    public virtual ICollection<Address> Addresses { get; set; } = [];
}
