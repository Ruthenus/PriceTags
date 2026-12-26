using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Standard")]
[Comment("Стандарти, що застосовуються до категорій товарів")]
public partial class Standard
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("code")]
    [StringLength(30)]
    [Required]
    public string Code { get; set; } = null!;  // ДСТУ, ISO, DIN, EN, IEEE

    [Column("name")]
    [StringLength(150)]
    [Comment("Повна назва стандарту")]
    public string? Name { get; set; }

    // Багато-до-багатьох з категоріями
    public virtual ICollection<Category> Categories { get; set; } = [];
}
