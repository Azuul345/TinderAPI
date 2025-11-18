using Microsoft.EntityFrameworkCore;

namespace TinderAPI.Models;

public partial class CompaniesContext : DbContext
{
    public CompaniesContext()
    {
    }

    public CompaniesContext(DbContextOptions<CompaniesContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Like> Likes { get; set; }

    public virtual DbSet<Photo> Photos { get; set; }

    public virtual DbSet<User> Users { get; set; }



    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Like>(entity =>
        {
            entity.HasKey(e => e.LikeId).HasName("PK__Likes__A2922CF486893B35");

            entity.Property(e => e.LikeId)
                .ValueGeneratedNever()
                .HasColumnName("LikeID");
            entity.Property(e => e.LikeedId).HasColumnName("LikeedID");
            entity.Property(e => e.LikerId).HasColumnName("LikerID");

            entity.HasOne(d => d.Likeed).WithMany(p => p.LikeLikeeds)
                .HasForeignKey(d => d.LikeedId)
                .HasConstraintName("FK__Likes__LikeedID__403A8C7D");

            entity.HasOne(d => d.Liker).WithMany(p => p.LikeLikers)
                .HasForeignKey(d => d.LikerId)
                .HasConstraintName("FK__Likes__LikerID__3F466844");
        });

        modelBuilder.Entity<Photo>(entity =>
        {
            entity.HasKey(e => e.PhotoId).HasName("PK__Photos__21B7B582D52A58AA");

            entity.Property(e => e.PhotoId)
                .ValueGeneratedNever()
                .HasColumnName("PhotoID");
            entity.Property(e => e.PhotoUrl)
                .HasColumnType("text")
                .HasColumnName("PhotoURL");
            entity.Property(e => e.UserId).HasColumnName("UserID");

            entity.HasOne(d => d.User).WithMany(p => p.Photos)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__Photos__UserID__3C69FB99");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CCAC129018D3");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("UserID");
            entity.Property(e => e.Bio)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.FirstName)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Gender)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.InterestedIn)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.LastName)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
