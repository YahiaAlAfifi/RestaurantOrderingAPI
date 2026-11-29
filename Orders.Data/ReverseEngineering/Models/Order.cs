using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Orders.Data.ReverseEngineering.Models;

[Index("CustomerId", Name = "IX_Orders_CustomerId")]
[Index("ResturantId", Name = "IX_Orders_ResturantId")]
public partial class Order
{
    [Key]
    public int Id { get; set; }

    public string CustomerId { get; set; } = null!;

    public int ResturantId { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? CreatedBy { get; set; }

    public string? UpdatedBy { get; set; }

    public bool IsDelete { get; set; }

    [ForeignKey("CustomerId")]
    [InverseProperty("Orders")]
    public virtual AspNetUser Customer { get; set; } = null!;

    [InverseProperty("Order")]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

    [ForeignKey("ResturantId")]
    [InverseProperty("Orders")]
    public virtual Resturant Resturant { get; set; } = null!;
}
