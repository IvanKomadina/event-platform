using EventPlatform.Api.Contracts;
using EventPlatform.Api.Domain;
using EventPlatform.Api.Persistence;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using System.Linq.Expressions;

namespace EventPlatform.Api.Inventory;

public sealed class PostgresTicketTierCatalog(PlatformDbContext db) : ITicketTierCatalog
{
    private static readonly Expression<Func<TicketTierEntity, TicketTierSummary>> ToSummary = tier =>
        new TicketTierSummary(
            tier.Id, tier.EventId, tier.Name, tier.Price, tier.Currency, tier.InventoryType, tier.Capacity,
            tier.Seats.OrderBy(seat => seat.RowLabel).ThenBy(seat => seat.SeatNumber)
                .Select(seat => new SeatSummary(seat.Id, seat.RowLabel, seat.SeatNumber)).ToList());

    public async Task<IReadOnlyList<TicketTierSummary>?> GetForEventAsync(Guid eventId, CancellationToken cancellationToken)
    {
        if (!await db.Events.AnyAsync(item => item.Id == eventId, cancellationToken))
        {
            return null;
        }

        return await db.TicketTiers.AsNoTracking()
            .Where(tier => tier.EventId == eventId)
            .OrderBy(tier => tier.Name)
            .Select(ToSummary)
            .ToListAsync(cancellationToken);
    }

    public Task<TicketTierSummary?> FindByIdAsync(Guid eventId, Guid tierId, CancellationToken cancellationToken) =>
        db.TicketTiers.AsNoTracking()
            .Where(tier => tier.EventId == eventId && tier.Id == tierId)
            .Select(ToSummary)
            .FirstOrDefaultAsync(cancellationToken);

    public async Task<TicketTierSummary?> CreateAsync(Guid eventId, CreateTicketTierRequest request, CancellationToken cancellationToken)
    {
        if (!await db.Events.AnyAsync(item => item.Id == eventId, cancellationToken))
        {
            return null;
        }

        var type = request.InventoryType!.Value;
        var tier = new TicketTierEntity
        {
            Id = Guid.NewGuid(),
            EventId = eventId,
            Name = request.Name.Trim(),
            Price = request.Price!.Value,
            Currency = request.Currency.ToUpperInvariant(),
            InventoryType = type,
            Capacity = type == InventoryType.Seated ? request.Seats!.Count : request.StandingCapacity!.Value
        };
        if (type == InventoryType.Seated)
        {
            tier.Seats = request.Seats!.Select(seat => new EventSeatEntity
            {
                Id = Guid.NewGuid(),
                EventId = eventId,
                TicketTierId = tier.Id,
                RowLabel = seat.RowLabel.Trim().ToUpperInvariant(),
                SeatNumber = seat.SeatNumber
            }).ToList();
        }

        db.TicketTiers.Add(tier);
        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception) when (exception.InnerException is PostgresException
            { SqlState: PostgresErrorCodes.UniqueViolation, ConstraintName: "ux_event_seats_position" })
        {
            throw new SeatPositionConflictException();
        }

        return new TicketTierSummary(tier.Id, tier.EventId, tier.Name, tier.Price, tier.Currency,
            tier.InventoryType, tier.Capacity, tier.Seats.OrderBy(seat => seat.RowLabel)
                .ThenBy(seat => seat.SeatNumber)
                .Select(seat => new SeatSummary(seat.Id, seat.RowLabel, seat.SeatNumber)).ToList());
    }
}
