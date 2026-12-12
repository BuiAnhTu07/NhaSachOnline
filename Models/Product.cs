using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace NhaSachOnline.Models;

public partial class Product
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [StringLength(200)]
    public string? Name { get; set; }

    [Column(TypeName = "money")]
    public decimal? Price { get; set; }

    public int? Quantity { get; set; }

    public string? Image { get; set; }

    [InverseProperty("Product")]
    public virtual ICollection<OrderLine> OrderLines { get; set; } = new List<OrderLine>();
}
