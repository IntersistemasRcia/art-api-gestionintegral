namespace core.Contracts;

public interface IPdfService
{
    byte[] CreatePdf(string html);
}
