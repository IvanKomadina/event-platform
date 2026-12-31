using Microsoft.EntityFrameworkCore;
using EventPlatform.Api.Domain;

namespace EventPlatform.Api.Persistence;

public sealed class PlatformDbContext(DbContextOptions<PlatformDbContext> options) : DbContext(options)
{
    public DbSet<OrganizerEntity> Organizers => Set<OrganizerEntity>();
    public DbSet<EventEntity> Events => Set<EventEntity>();
    public DbSet<TicketTierEntity> TicketTiers => Set<TicketTierEntity>();
    public DbSet<EventSeatEntity> EventSeats => Set<EventSeatEntity>();
    public DbSet<ReservationHoldEntity> ReservationHolds => Set<ReservationHoldEntity>();
    public DbSet<HoldSeatEntity> HoldSeats => Set<HoldSeatEntity>();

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

        var tiers = modelBuilder.Entity<TicketTierEntity>();
        tiers.ToTable("ticket_tiers", table =>
        {
            table.HasCheckConstraint("ck_ticket_tiers_capacity", "\"Capacity\" > 0");
            table.HasCheckConstraint("ck_ticket_tiers_price", "\"Price\" >= 0");
        });
        tiers.HasKey(x => x.Id);
        tiers.Property(x => x.Id).ValueGeneratedNever();
        tiers.Property(x => x.Name).HasMaxLength(100).IsRequired();
        tiers.Property(x => x.Currency).HasMaxLength(3).IsRequired();
        tiers.Property(x => x.Price).HasPrecision(12, 2);
        tiers.Property(x => x.InventoryType).HasConversion<string>().HasMaxLength(16);
        tiers.HasOne(x => x.Event).WithMany(x => x.TicketTiers)
            .HasForeignKey(x => x.EventId).OnDelete(DeleteBehavior.Restrict);
        tiers.HasAlternateKey(x => new { x.EventId, x.Id });

        var seats = modelBuilder.Entity<EventSeatEntity>();
        seats.ToTable("event_seats");
        seats.HasKey(x => x.Id);
        seats.Property(x => x.Id).ValueGeneratedNever();
        seats.Property(x => x.RowLabel).HasMaxLength(12).IsRequired();
        seats.HasOne(x => x.TicketTier).WithMany(x => x.Seats)
            .HasForeignKey(x => new { x.EventId, x.TicketTierId })
            .HasPrincipalKey(x => new { x.EventId, x.Id })
            .OnDelete(DeleteBehavior.Restrict);
        seats.HasIndex(x => new { x.EventId, x.RowLabel, x.SeatNumber })
            .IsUnique().HasDatabaseName("ux_event_seats_position");

        var holds = modelBuilder.Entity<ReservationHoldEntity>();
        holds.ToTable("reservation_holds", table =>
            table.HasCheckConstraint("ck_reservation_holds_quantity", "\"Quantity\" > 0"));
        holds.HasKey(x => x.Id);
        holds.Property(x => x.Id).ValueGeneratedNever();
        holds.Property(x => x.Status).HasConversion<string>().HasMaxLength(16);
        holds.HasOne(x => x.TicketTier).WithMany().HasForeignKey(x => x.TicketTierId)
            .OnDelete(DeleteBehavior.Restrict);
        holds.HasIndex(x => new { x.TicketTierId, x.Status, x.ExpiresAt });
        holds.HasIndex(x => new { x.Status, x.ExpiresAt });

        var holdSeats = modelBuilder.Entity<HoldSeatEntity>();
        holdSeats.ToTable("reservation_hold_seats");
        holdSeats.HasKey(x => new { x.HoldId, x.SeatId });
        holdSeats.HasOne(x => x.Hold).WithMany(x => x.Seats).HasForeignKey(x => x.HoldId)
            .OnDelete(DeleteBehavior.Restrict);
        holdSeats.HasOne(x => x.Seat).WithMany().HasForeignKey(x => x.SeatId)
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
