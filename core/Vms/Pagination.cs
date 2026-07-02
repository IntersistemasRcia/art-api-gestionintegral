namespace core.Vms;

public class Pagination<T>
{
    public int Index { get; set; }

    public int Size { get; set; }

    public int Pages { get => Convert.ToInt32(Math.Ceiling(Count / Convert.ToDecimal(Size == 0 ? 1 : Size))); }

    public int Count { get; set; }

    public IReadOnlyList<T>? Data { get; set; }
}
