using EventPlatform.Api.Contracts;
using EventPlatform.Api.Domain;
using EventPlatform.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPlatform.Api.Reservations;

public sealed class PostgresHoldService(PlatformDbContext db) : IHoldService
{
    public static readonly TimeSpan HoldDuration = TimeSpan.FromMinutes(8);

    public async Task<HoldCreationResult> CreateAsync(
        Guid eventId, Guid tierId, CreateHoldRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(cancellationToken);

        // All hold creation for a tier takes this row lock before checking availability.
        var tiers = await db.TicketTiers.FromSqlInterpolated(
                $"SELECT * FROM ticket_tiers WHERE \"Id\" = {tierId} AND \"EventId\" = {eventId} FOR UPDATE")
            .ToListAsync(cancellationToken);
        var tier = tiers.SingleOrDefault();
        if (tier is null)
        {
            return new(HoldOutcome.TierNotFound);
        }

        var now = await DatabaseClock.UtcNowAsync(db, cancellationToken);
        var seatIds = request.SeatIds ?? [];
        int quantity;
        if (tier.InventoryType == InventoryType.Seated)
        {
            if (request.Quantity is not null || seatIds.Count == 0 || seatIds.Distinct().Count() != seatIds.Count)
            {
                return new(HoldOutcome.InvalidSelection, Message: "Provide distinct seat IDs and omit quantity for a seated tier.");
            }

            var matchingSeats = await db.EventSeats.CountAsync(
                seat => seat.TicketTierId == tierId && seat.EventId == eventId && seatIds.Contains(seat.Id), cancellationToken);
            if (matchingSeats != seatIds.Count)
            {
                return new(HoldOutcome.InvalidSelection, Message: "Every seat must belong to this tier.");
            }

            var occupied = await db.HoldSeats.AnyAsync(
                seat => seatIds.Contains(seat.SeatId) && seat.Hold.Status == HoldStatus.Active && seat.Hold.ExpiresAt > now,
                cancellationToken);
            if (occupied)
            {
                return new(HoldOutcome.Unavailable, Message: "One or more seats are already reserved.");
            }
            quantity = seatIds.Count;
        }
        else
        {
            if (seatIds.Count != 0 || request.Quantity is not > 0)
            {
                return new(HoldOutcome.InvalidSelection, Message: "Provide a positive quantity and omit seats for a standing tier.");
            }

            quantity = request.Quantity.Value;
            var reserved = await db.ReservationHolds
                .Where(hold => hold.TicketTierId == tierId && hold.Status == HoldStatus.Active && hold.ExpiresAt > now)
                .SumAsync(hold => (int?)hold.Quantity, cancellationToken) ?? 0;
            if (quantity > tier.Capacity - reserved)
            {
                return new(HoldOutcome.Unavailable, Message: "The requested quantity exceeds the available capacity.");
            }
        }

        var hold = new ReservationHoldEntity
        {
            Id = Guid.NewGuid(),
            TicketTierId = tierId,
            Quantity = quantity,
            CreatedAt = now,
            ExpiresAt = now.Add(HoldDuration),
            Status = HoldStatus.Active,
            Seats = seatIds.Select(id => new HoldSeatEntity { SeatId = id }).ToList()
        };
        db.ReservationHolds.Add(hold);
        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return new(HoldOutcome.Created, ToSummary(hold, eventId, now));
    }

    public async Task<HoldSummary?> FindAsync(Guid holdId, CancellationToken cancellationToken)
    {
        var hold = await db.ReservationHolds.AsNoTracking()
            .Include(item => item.TicketTier)
            .Include(item => item.Seats)
            .SingleOrDefaultAsync(item => item.Id == holdId, cancellationToken);
        if (hold is null) return null;

        var now = await DatabaseClock.UtcNowAsync(db, cancellationToken);
        return ToSummary(hold, hold.TicketTier.EventId, now);
    }

    public async Task<HoldSummary?> ReleaseAsync(Guid holdId, CancellationToken cancellationToken)
    {
        var now = await DatabaseClock.UtcNowAsync(db, cancellationToken);
        await db.ReservationHolds
            .Where(hold => hold.Id == holdId && hold.Status == HoldStatus.Active && hold.ExpiresAt > now)
            .ExecuteUpdateAsync(update => update.SetProperty(hold => hold.Status, HoldStatus.Released), cancellationToken);
        return await FindAsync(holdId, cancellationToken);
    }

    public async Task<TierAvailability?> GetAvailabilityAsync(Guid eventId, Guid tierId, CancellationToken cancellationToken)
    {
        var tier = await db.TicketTiers.AsNoTracking().Include(item => item.Seats)
            .SingleOrDefaultAsync(item => item.Id == tierId && item.EventId == eventId, cancellationToken);
        if (tier is null) return null;

        var now = await DatabaseClock.UtcNowAsync(db, cancellationToken);
        var holds = await db.ReservationHolds.AsNoTracking().Include(item => item.Seats)
            .Where(item => item.TicketTierId == tierId && item.Status == HoldStatus.Active && item.ExpiresAt > now)
            .ToListAsync(cancellationToken);
        var reservedSeats = holds.SelectMany(hold => hold.Seats).Select(seat => seat.SeatId).ToHashSet();
        var seats = tier.Seats.OrderBy(seat => seat.RowLabel).ThenBy(seat => seat.SeatNumber)
            .Select(seat => new SeatAvailability(seat.Id, seat.RowLabel, seat.SeatNumber,
                reservedSeats.Contains(seat.Id) ? SeatState.Reserved : SeatState.Available)).ToList();
        return new TierAvailability(tier.Id, tier.InventoryType, tier.Capacity, tier.Capacity - holds.Sum(hold => hold.Quantity), seats);
    }

    public async Task<int> ExpireAsync(CancellationToken cancellationToken)
    {
        var now = await DatabaseClock.UtcNowAsync(db, cancellationToken);
        return await db.ReservationHolds
            .Where(hold => hold.Status == HoldStatus.Active && hold.ExpiresAt <= now)
            .ExecuteUpdateAsync(update => update.SetProperty(hold => hold.Status, HoldStatus.Expired), cancellationToken);
    }

    private static HoldSummary ToSummary(ReservationHoldEntity hold, Guid eventId, DateTimeOffset now) =>
        new(hold.Id, eventId, hold.TicketTierId, hold.Quantity, hold.Seats.Select(seat => seat.SeatId).ToList(),
            hold.CreatedAt, hold.ExpiresAt,
            hold.Status == HoldStatus.Active && hold.ExpiresAt <= now ? HoldStatus.Expired : hold.Status);
}
