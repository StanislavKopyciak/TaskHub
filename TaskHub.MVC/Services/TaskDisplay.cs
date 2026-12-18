using System.Globalization;

namespace TaskHub.MVC.Services;

public static class TaskDisplay
{
    private static readonly CultureInfo Ukrainian = CultureInfo.GetCultureInfo("uk-UA");
    public static string Number(double? value) => value?.ToString("0.00", Ukrainian) ?? "—";
    public static string Duration(double? minutes)
    {
        if (minutes is null) return "Не вказано";
        var n = (long)Math.Round(Math.Abs(minutes.Value), MidpointRounding.AwayFromZero);
        string sign = minutes.Value < 0 ? "−" : "";
        if (minutes.Value != 0 && n == 0) return sign + "менше 1 хв";
        long hours = n / 60;
        return hours > 0 ? $"{sign}{hours} год {n % 60} хв" : $"{sign}{n} хв";
    }
}
