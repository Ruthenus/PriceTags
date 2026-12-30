using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Market")]
[Comment("Ринки збуту країн")]
public partial class Market
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(80)]
    [Required]
    public string Name { get; set; } = null!; // B2B, B2C, Retail, Online тощо

    [Column("description")]
    [StringLength(200)]
    public string? Description { get; set; }

    // Багато-до-багатьох з країнами
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/many-to-many
    public virtual ICollection<Country> Countries { get; set; } = [];
}
