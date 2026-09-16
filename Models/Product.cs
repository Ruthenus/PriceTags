using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Product")]
[Comment("Основна таблиця товарів")]
public partial class Product
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("product_type")]
    [StringLength(50)]
    public string? ProductType { get; set; }

    [Column("id_category")]
    public int? IdCategory { get; set; }

    [Column("price_EUR", TypeName = "money")]
    [Range(0, float.MaxValue, ErrorMessage = "Ціна не може бути від'ємною!")]
    public decimal? PriceEur { get; set; }

    [Column("quantity")]
    [Range(0, int.MaxValue)]
    public int? Quantity { get; set; }

    [Column("id_producer")]
    public int? IdProducer { get; set; }

    [Column("id_ordering")]
    public int? IdOrdering { get; set; }

    [Column("id_discount")]
    public int? IdDiscount { get; set; }

    [InverseProperty("IdProductNavigation")]
    public virtual ICollection<Delivery> Deliveries { get; set; } = [];

    [ForeignKey("IdCategory")]
    [InverseProperty("Products")]
    public virtual Category? IdCategoryNavigation { get; set; }

    [ForeignKey("IdDiscount")]
    [InverseProperty("Products")]
    public virtual Discount? IdDiscountNavigation { get; set; }

    [ForeignKey("IdOrdering")]
    [InverseProperty("Products")]
    public virtual Ordering? IdOrderingNavigation { get; set; }

    [ForeignKey("IdProducer")]
    [InverseProperty("Products")]
    public virtual Producer? IdProducerNavigation { get; set; }

    [InverseProperty("IdProductNavigation")]
    public virtual ICollection<Warranty> Warranties { get; set; } = [];

    public virtual ICollection<Label> Labels { get; set; } = [];
}
