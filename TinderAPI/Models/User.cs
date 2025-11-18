using System;
using System.Collections.Generic;

namespace TinderAPI.Models;

public partial class User
{
    public int UserId { get; set; }

    public string? FirstName { get; set; }

    public string? LastName { get; set; }

    public int? Age { get; set; }

    public string? Gender { get; set; }

    public string? InterestedIn { get; set; }

    public string? Bio { get; set; }

    public virtual ICollection<Like> LikeLikeeds { get; set; } = new List<Like>();

    public virtual ICollection<Like> LikeLikers { get; set; } = new List<Like>();

    public virtual ICollection<Photo> Photos { get; set; } = new List<Photo>();
}
