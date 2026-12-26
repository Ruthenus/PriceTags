using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

// Категорія товарів
[Table("Category")]
public partial class Category
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(50)]
    public string? Name { get; set; }

    // Один-до-багатьох: категорія має багато товарів
    [InverseProperty("IdCategoryNavigation")]
    public virtual ICollection<Product> Products { get; set; } = [];

    // Багато-до-багатьох зі стандартами
    public virtual ICollection<Standard> Standards { get; set; } = []; 
}
