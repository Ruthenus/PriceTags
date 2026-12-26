using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

// Гарантійний запис для товару
[Table("Warranty")]
public partial class Warranty
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    // Обов'язковий зовнішній ключ на товар
    [Column("id_product")]
    public int IdProduct { get; set; }

    [Column("price_EUR", TypeName = "money")]
    public decimal? PriceEur { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [Column("warranty_end_date")]
    public DateOnly? WarrantyEndDate { get; set; }

    [ForeignKey("IdProduct")]
    [InverseProperty("Warranties")]
    public required virtual Product IdProductNavigation { get; set; }
}
