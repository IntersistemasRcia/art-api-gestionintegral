namespace APIArt.logic.Helpers;

internal static class DateTimeHelper
{
    public static int ConvertirFecha(DateTime pFechaNormal)
    {
        DateTime FechaBase = new DateTime(1801, 01, 01);
        int FechaClarion = ((TimeSpan)(pFechaNormal - FechaBase.AddDays(-4))).Days;
        return FechaClarion;
    }
}
