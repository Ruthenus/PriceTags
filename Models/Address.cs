using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

// Data Annotations для мапінгу та валідації
// https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations
// https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.schema

namespace PriceTags.Models;

// Клас відповідає таблиці "Address"
[Table("Address")]
public partial class Address
{
    // Первинний ключ
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Column("street")]
    [StringLength(50)]
    public string? Street { get; set; }

    // Обов'язковий зовнішній ключ на місто
    [Column("id_city")]
    public int IdCity { get; set; }

    // Навігаційна властивість (обов'язкова)
    [ForeignKey("IdCity")]
    [InverseProperty("Addresses")]
    public required virtual City IdCityNavigation { get; set; }
    // https://learn.microsoft.com/en-us/ef/core/miscellaneous/nullable-reference-types#required-navigation-properties
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/conventions
    // https://learn.microsoft.com/en-us/ef/core/modeling/relationships/mapping-attributes#inversepropertyattribute
    // https://stackoverflow.com/questions/40480601/what-is-difference-between-inverse-property-and-foreign-key-in-entity-framework

    // Багато-до-багатьох: адреса може належати багатьом виробникам
    // Ініціалізація колекції (щоб уникнути NullReferenceException)
    public virtual ICollection<Producer> Producers { get; set; } = [];

    // Багато-до-багатьох: адреса може належати багатьом постачальникам
    public virtual ICollection<Supplier> Suppliers { get; set; } = [];
}
