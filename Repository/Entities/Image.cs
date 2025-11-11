using System;
using System.Collections.Generic;

namespace Repository.Entities;

public partial class Image
{
    public int ImageId { get; set; }

    public int PostId { get; set; }

    public string? ImageUrl { get; set; }

    public virtual Post Post { get; set; } = null!;
}
