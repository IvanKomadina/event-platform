using Microsoft.EntityFrameworkCore;

namespace EventPlatform.Api.Persistence;

public sealed class PlatformDbContext(DbContextOptions<PlatformDbContext> options) : DbContext(options)
{
    public DbSet<OrganizerEntity> Organizers => Set<OrganizerEntity>();
    public DbSet<EventEntity> Events => Set<EventEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var organizers = modelBuilder.Entity<OrganizerEntity>();
        organizers.ToTable("organizers");
        organizers.HasKey(x => x.Id);
        organizers.Property(x => x.Id).ValueGeneratedNever();
        organizers.Property(x => x.Name).HasMaxLength(100).IsRequired();
        organizers.Property(x => x.Description).HasMaxLength(500);

        var events = modelBuilder.Entity<EventEntity>();
        events.ToTable("events");
        events.HasKey(x => x.Id);
        events.Property(x => x.Id).ValueGeneratedNever();
        events.Property(x => x.Title).HasMaxLength(150).IsRequired();
        events.Property(x => x.Venue).HasMaxLength(200).IsRequired();
        events.HasOne(x => x.Organizer)
            .WithMany()
            .HasForeignKey(x => x.OrganizerId)
            .OnDelete(DeleteBehavior.Restrict);

        var organizerId = Guid.Parse("9f76b572-4767-4899-b9a0-294b19f00201");
        organizers.HasData(new OrganizerEntity
        {
            Id = organizerId,
            Name = "Gather Studio",
            Description = "Sample event organizer"
        });
        events.HasData(
            new { Id = Guid.Parse("d8bc47bd-9bc5-49e5-ae2d-2f4cf0c91201"), Title = "Summer Courtyard Concert", Venue = "Courtyard Stage", StartsAt = new DateTimeOffset(2027, 7, 17, 17, 30, 0, TimeSpan.Zero), OrganizerId = organizerId },
            new { Id = Guid.Parse("d8bc47bd-9bc5-49e5-ae2d-2f4cf0c91202"), Title = "City Jazz Evening", Venue = "Jazz Hall", StartsAt = new DateTimeOffset(2027, 9, 10, 18, 0, 0, TimeSpan.Zero), OrganizerId = organizerId });
    }
}
