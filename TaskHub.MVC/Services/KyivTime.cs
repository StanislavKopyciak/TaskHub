using System.Globalization;

namespace TaskHub.MVC.Services;

public static class KyivTime
{
    private static readonly TimeZoneInfo Zone = FindZone();
    public static TimeZoneInfo TimeZone => Zone;
    private static TimeZoneInfo FindZone()
    {
        foreach (var id in new[] { "Europe/Kyiv", "Europe/Kiev", "FLE Standard Time" })
        {
            if (TimeZoneInfo.TryFindSystemTimeZoneById(id, out var zone)) return zone;
        }
        throw new InvalidOperationException("Kyiv time zone data is unavailable.");
    }

    public static bool TryToUtc(DateTime? local, out DateTime utc)
    {
        utc = default;
        if (!local.HasValue || local.Value.Kind != DateTimeKind.Unspecified ||
            local.Value.Year < 2 || local.Value.Year > 9998)
            return false;
        var wall = local.Value;
        if (Zone.IsInvalidTime(wall) || Zone.IsAmbiguousTime(wall)) return false;
        utc = TimeZoneInfo.ConvertTimeToUtc(wall, Zone);
        return true;
    }

    public static DateTime? ToLocal(DateTime? utc) =>
        utc.HasValue && utc.Value != default
            ? TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utc.Value, DateTimeKind.Utc), Zone)
            : null;

    public static string Display(DateTime? utc) =>
        ToLocal(utc)?.ToString("dd.MM.yyyy HH:mm", CultureInfo.InvariantCulture) ?? "Не вказано";
}
