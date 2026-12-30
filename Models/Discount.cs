using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

// Необов'язкова знижка, яку можна застосувати до товарів
[Table("Discount")]
public partial class Discount
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    [Column("discount_percent")]
    [Range(0, 100, ErrorMessage = "Відсоток знижки має бути від 0 до 100")]
    public float? DiscountPercent { get; set; }
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.rangeattribute

    // Один-до-багатьох (з боку товару — необов'язковий)
    [InverseProperty("IdDiscountNavigation")]
    public virtual ICollection<Product> Products { get; set; } = [];
}
