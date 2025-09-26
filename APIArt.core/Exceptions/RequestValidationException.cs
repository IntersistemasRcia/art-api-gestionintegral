//using FluentValidation.Results;

namespace APIArt.core.Exceptions;

public class RequestValidationException(string message) : ApplicationException(message)
{
    public RequestValidationException() : this("Se presentaron uno o mas errores de validación") { }

	//public RequestValidationException(IEnumerable<ValidationFailure> failures) : this()
	//{
	//    Errors = failures
	//        .GroupBy(e => e.PropertyName, e => e.ErrorMessage)
	//        .ToDictionary(failureGroup => failureGroup.Key, failureGroup => failureGroup.ToArray());
	//}

	public IDictionary<string, string[]> Errors { get; } = new Dictionary<string, string[]>();
}

