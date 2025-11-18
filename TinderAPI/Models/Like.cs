using System;
using System.Collections.Generic;

namespace TinderAPI.Models;

public partial class Like
{
    public int LikeId { get; set; }

    public int? LikerId { get; set; }

    public int? LikeedId { get; set; }

    public virtual User? Likeed { get; set; }

    public virtual User? Liker { get; set; }
}
