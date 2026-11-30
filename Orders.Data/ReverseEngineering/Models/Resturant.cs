using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Orders.Data.ReverseEngineering.Models;

public partial class Resturant
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? LogoUrl { get; set; }

    public string Phone { get; set; } = null!;

    [Column(TypeName = "decimal(9, 6)")]
    public decimal? Latitude { get; set; }

    [Column(TypeName = "decimal(9, 6)")]
    public decimal? Longitude { get; set; }

    public string? Address { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public bool IsDelete { get; set; }

    [InverseProperty("Resturant")]
    public virtual ICollection<Meal> Meals { get; set; } = new List<Meal>();

    [InverseProperty("Resturant")]
    public virtual ICollection<Order> Orders { get; set; } = new List<Order>();
}
