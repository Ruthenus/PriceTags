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

    [Column("id_region")]
    public int? IdRegion { get; set; }

    [InverseProperty("IdCityNavigation")]
    public virtual ICollection<Address> Addresses { get; set; } = new List<Address>();

    [ForeignKey("IdRegion")]
    [InverseProperty("Cities")]
    public virtual Region? IdRegionNavigation { get; set; }
}
