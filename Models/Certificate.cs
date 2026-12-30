using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace PriceTags.Models;

[Table("Certificate")]
[Comment("Сертифікати якості, безпеки від виробників")]
public partial class Certificate
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("name")]
    [StringLength(100)]
    [Required]
    public string Name { get; set; } = null!; // ISO 9001, CE, RoHS тощо
    // https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.requiredattribute

    [Column("issued_by")]
    [StringLength(100)]
    [Comment("Орган, що видав сертифікат")]
    public string? IssuedBy { get; set; }

    [Column("valid_until")]
    public DateOnly? ValidUntil { get; set; }
    // https://learn.microsoft.com/en-us/dotnet/api/system.dateonly

    // Багато-до-багатьох з виробниками
    public virtual ICollection<Producer> Producers { get; set; } = [];
}
