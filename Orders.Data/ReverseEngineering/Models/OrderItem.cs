using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Orders.Data.ReverseEngineering.Models;

[PrimaryKey("OrderId", "MealId")]
[Index("MealId", Name = "IX_OrderItems_MealId")]
public partial class OrderItem
{
    [Key]
    public int OrderId { get; set; }

    [Key]
    public int MealId { get; set; }

    public int Quantity { get; set; }

    [ForeignKey("MealId")]
    [InverseProperty("OrderItems")]
    public virtual Meal Meal { get; set; } = null!;

    [ForeignKey("OrderId")]
    [InverseProperty("OrderItems")]
    public virtual Order Order { get; set; } = null!;
}
