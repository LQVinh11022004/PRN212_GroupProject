using System;
using System.Collections.Generic;

namespace Repository.Entities;

public partial class Review
{
    public int ReviewId { get; set; }

    public int TransId { get; set; }

    public int FromUserId { get; set; }

    public int ToUserId { get; set; }

    public int? Rating { get; set; }

    public string? Comment { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual Transaction Trans { get; set; } = null!;
    public virtual User FromUser { get; set; } = null!;
    public virtual User ToUser { get; set; } = null!;
}
