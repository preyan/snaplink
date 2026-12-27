using Microsoft.EntityFrameworkCore;
using SnapLink.Api.Models;

namespace SnapLink.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ShortLink> ShortLinks => Set<ShortLink>();

    public DbSet<ClickEvent> ClickEvents => Set<ClickEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ShortLink>(entity =>
        {
            entity.ToTable("short_links");
            entity.HasKey(shortLink => shortLink.Id);
            entity.Property(shortLink => shortLink.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(shortLink => shortLink.ShortCode).HasColumnName("short_code").HasMaxLength(16).IsRequired();
            entity.Property(shortLink => shortLink.OriginalUrl).HasColumnName("original_url").IsRequired();
            entity.Property(shortLink => shortLink.CustomAlias).HasColumnName("custom_alias").IsRequired();
            entity.Property(shortLink => shortLink.CreatedAt).HasColumnName("created_at").IsRequired();
            entity.Property(shortLink => shortLink.ExpiresAt).HasColumnName("expires_at");
            entity.Property(shortLink => shortLink.ClickCount).HasColumnName("click_count").IsRequired();
            entity.HasIndex(shortLink => shortLink.ShortCode).IsUnique();
        });

        modelBuilder.Entity<ClickEvent>(entity =>
        {
            entity.ToTable("click_events");
            entity.HasKey(clickEvent => clickEvent.Id);
            entity.Property(clickEvent => clickEvent.Id).HasColumnName("id").UseIdentityColumn();
            entity.Property(clickEvent => clickEvent.ShortLinkId).HasColumnName("short_link_id").IsRequired();
            entity.Property(clickEvent => clickEvent.ClickedAt).HasColumnName("clicked_at").IsRequired();
            entity.Property(clickEvent => clickEvent.Referrer).HasColumnName("referrer");
            entity.Property(clickEvent => clickEvent.UserAgent).HasColumnName("user_agent");
            entity.HasIndex(clickEvent => new { clickEvent.ShortLinkId, clickEvent.ClickedAt })
                .IsDescending(false, true);
            entity.HasOne(clickEvent => clickEvent.ShortLink)
                .WithMany(shortLink => shortLink.ClickEvents)
                .HasForeignKey(clickEvent => clickEvent.ShortLinkId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
