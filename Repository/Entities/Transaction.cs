using System;
using System.Collections.Generic;

namespace Repository.Entities;

public partial class Transaction
{
    public int TransId { get; set; }

    public int PostId { get; set; }

    public int BuyerId { get; set; }

    public int SellerId { get; set; }

    public decimal FinalPrice { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual User Buyer { get; set; } = null!;

    public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

    public virtual Post Post { get; set; } = null!;

    public virtual ICollection<Review> Reviews { get; set; } = new List<Review>();

    public virtual User Seller { get; set; } = null!;
}
