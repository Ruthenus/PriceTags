using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("City")]
public partial class City
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    // Обов'язковий зовнішній ключ на регіон
    [Column("id_region")]
    public int IdRegion { get; set; }
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions

    // Один-до-багатьох: місто має багато адрес
    [InverseProperty("IdCityNavigation")]
    public virtual ICollection<Address> Addresses { get; set; } = [];

    [ForeignKey("IdRegion")]
    [InverseProperty("Cities")]
    public required virtual Region IdRegionNavigation { get; set; }
}
