namespace APIArt.core.Exceptions;

public class NotFoundException(string message) : ApplicationException(message)
{
    public NotFoundException(string className, object key) : this($"Entity \"{className}\" ({key}) no fue encontrado")
    {

    }
}

