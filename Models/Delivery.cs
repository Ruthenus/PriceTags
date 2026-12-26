using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

// Поставка товару від постачальника
[Table("Delivery")]
public partial class Delivery
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    // Обов'язкові зовнішні ключі
    [Column("id_product")]
    public int IdProduct { get; set; }

    [Column("id_supplier")]
    public int IdSupplier { get; set; }

    [Column("price_EUR", TypeName = "money")]
    public decimal? PriceEur { get; set; }

    [Column("quantity")]
    public int? Quantity { get; set; }

    [Column("date_of_delivery")]
    public DateOnly? DateOfDelivery { get; set; }

    [ForeignKey("IdProduct")]
    [InverseProperty("Deliveries")]
    public required virtual Product IdProductNavigation { get; set; }

    [ForeignKey("IdSupplier")]
    [InverseProperty("Deliveries")]
    public required virtual Supplier IdSupplierNavigation { get; set; }
}
