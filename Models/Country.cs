using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Country")]
public partial class Country
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    // Один-до-багатьох: країна має багато регіонів
    [InverseProperty("IdCountryNavigation")]
    public virtual ICollection<Region> Regions { get; set; } = [];

    // Багато-до-багатьох з ринками збуту
    public virtual ICollection<Market> Markets { get; set; } = [];
}
