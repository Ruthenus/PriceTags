using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Region")]
public partial class Region
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    // Обов'язковий зовнішній ключ на країну
    [Column("id_country")]
    public int IdCountry { get; set; }

    // Один-до-багатьох: регіон має багато міст
    [InverseProperty("IdRegionNavigation")]
    public virtual ICollection<City> Cities { get; set; } = [];

    [ForeignKey("IdCountry")]
    [InverseProperty("Regions")]
    public required virtual Country IdCountryNavigation { get; set; }
}
