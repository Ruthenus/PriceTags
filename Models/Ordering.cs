using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

// Необов'язковий варіант замовлення / упаковки для товарів
[Table("Ordering")]
public partial class Ordering
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("order_code")]
    [StringLength(50)]
    public string? OrderCode { get; set; }

    [Column("price_EUR", TypeName = "money")]
    public decimal? PriceEur { get; set; }

    [Column("packing_unit")]
    [StringLength(20)]
    public string? PackingUnit { get; set; }

    [Column("min_order_quantity")]
    public short? MinOrderQuantity { get; set; }
    // https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/integral-numeric-types

    // Один-до-багатьох (з боку товару — необов'язковий)
    [InverseProperty("IdOrderingNavigation")]
    public virtual ICollection<Product> Products { get; set; } = [];
}
