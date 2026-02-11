namespace APIArt.core.Contracts;

public class SqlInformation
{
    ///<summary>DefaultConnection</summary>
    public static SqlInformation Default { get => new("DefaultConnection"); }
    ///<summary>ARTAuthConnection</summary>
    public static SqlInformation ARTAuth { get => new("ARTAuthConnection"); }

    public string Name { get; init; }
    private SqlInformation(string name) { Name = name; }
    public override string ToString() => Name;
}
