using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Label")]
public partial class Label
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    [Required]
    public string Name { get; set; } = null!; // преміум, новинка, розпродаж

    [Column("color_hex")]
    [StringLength(7)]
    [RegularExpression(@"^#([A-Fa-f0-9]{6}|[A-Fa-f0-9]{3})$",
        ErrorMessage = "Невірний формат HEX-кольору!")]
    [Comment("Колір мітки у форматі #RRGGBB")]
    public string? ColorHex { get; set; }

    public virtual ICollection<Product> Products { get; set; } = [];
}
