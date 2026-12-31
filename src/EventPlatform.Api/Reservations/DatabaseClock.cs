using EventPlatform.Api.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EventPlatform.Api.Reservations;

internal static class DatabaseClock
{
    public static Task<DateTimeOffset> UtcNowAsync(PlatformDbContext db, CancellationToken cancellationToken) =>
        db.Database.SqlQueryRaw<DateTimeOffset>("SELECT clock_timestamp() AS \"Value\"")
            .SingleAsync(cancellationToken);
}
