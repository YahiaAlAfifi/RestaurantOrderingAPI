using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Orders.Data.ReverseEngineering.Models;

[Index("CategoryId", Name = "IX_Meals_CategoryId")]
[Index("ResturantId", Name = "IX_Meals_ResturantId")]
public partial class Meal
{
    [Key]
    public int Id { get; set; }

    public string Name { get; set; } = null!;

    public string? Description { get; set; }

    public string? Image { get; set; }

    public float Price { get; set; }

    public float? DiscountValue { get; set; }

    public int ResturantId { get; set; }

    public int CategoryId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public bool IsDelete { get; set; }

    [ForeignKey("CategoryId")]
    [InverseProperty("Meals")]
    public virtual Category Category { get; set; } = null!;

    [InverseProperty("Meal")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [ForeignKey("ResturantId")]
    [InverseProperty("Meals")]
    public virtual Resturant Resturant { get; set; } = null!;
}
