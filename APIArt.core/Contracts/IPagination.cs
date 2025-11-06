namespace APIArt.core.Contracts;

public interface IPagination
{
    int PageIndex { get; set; }
    int PageSize { get; set; }

    // Defaults
    public const int DefaultPageIndex = 1;
    public const int DefaultPageSize = 25;
}
