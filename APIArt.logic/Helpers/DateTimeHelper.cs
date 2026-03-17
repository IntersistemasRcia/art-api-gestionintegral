namespace APIArt.logic.Helpers;

public static class DateTimeHelper
{
    // Fecha base de Clarion: 28 de diciembre de 1800
    private static readonly DateTime ClarionBaseDate = new DateTime(1800, 12, 28);
    public static int ConvertirFecha(DateTime pFechaNormal)
    {
        DateTime FechaBase = new DateTime(1801, 01, 01);
        int FechaClarion = ((TimeSpan)(pFechaNormal - FechaBase.AddDays(-4))).Days;
        return FechaClarion;
    }

    /// </summary>
    public static int ToClarionDate(DateTime date)
    {
        TimeSpan difference = date.Date - ClarionBaseDate;
        return (int)difference.TotalDays;
    }

    /// <summary>
    /// Convierte un DateTime de .NET a formato Clarion Time (centésimas de segundo desde medianoche)
    /// </summary>
    public static int ToClarionTime(DateTime dateTime)
    {
        TimeSpan timeSinceMidnight = dateTime.TimeOfDay;
        return (int)(timeSinceMidnight.TotalSeconds * 100);
    }

    public static DateTime? FromClarionDate(int? clarionDate)
    {
        return clarionDate.HasValue ? ClarionBaseDate.AddDays(clarionDate.Value) : null;
    }

    /// <summary>
    /// Convierte un Clarion Time a TimeSpan
    /// </summary>
    public static TimeSpan FromClarionTime(int clarionTime)
    {
        double seconds = clarionTime / 100.0;
        return TimeSpan.FromSeconds(seconds);
    }

    /// <summary>
    /// Convierte un Clarion Date y Time a DateTime de .NET
    /// </summary>
    public static DateTime? FromClarionDateTime(int? clarionDate, int? clarionTime)
    {
        DateTime? date = FromClarionDate(clarionDate);
        if (!date.HasValue)
        {
            return null;
        }

        TimeSpan? time = clarionTime.HasValue ? FromClarionTime(clarionTime.Value) : (TimeSpan?)null;
        if (!time.HasValue)
        {
            return null;
        }

        return date.Value.Add(time.Value);
    }
}