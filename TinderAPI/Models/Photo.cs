using System;
using System.Collections.Generic;

namespace TinderAPI.Models;

public partial class Photo
{
    public int PhotoId { get; set; }

    public int? UserId { get; set; }

    public string? PhotoUrl { get; set; }

    public virtual User? User { get; set; }
}
