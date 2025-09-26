namespace APIArt.core.Exceptions;
public class ForbiddenException(string message, dynamic detail = null) : ApplicationException(message)
{
	public dynamic Detail { get; } = detail;
}
