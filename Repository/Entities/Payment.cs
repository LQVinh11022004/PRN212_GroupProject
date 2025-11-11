using System;
using System.Collections.Generic;

namespace Repository.Entities;

public partial class Payment
{
    public int PaymentId { get; set; }

    public int TransId { get; set; }

    public decimal Amount { get; set; }

    public string? Method { get; set; }

    public string? Status { get; set; }

    public DateTime? PaidAt { get; set; }

    public virtual Transaction Trans { get; set; } = null!;
}
