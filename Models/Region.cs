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

    [Column("id_country")]
    public int? IdCountry { get; set; }

    [InverseProperty("IdRegionNavigation")]
    public virtual ICollection<City> Cities { get; set; } = new List<City>();

    [ForeignKey("IdCountry")]
    [InverseProperty("Regions")]
    public virtual Country? IdCountryNavigation { get; set; }
}
