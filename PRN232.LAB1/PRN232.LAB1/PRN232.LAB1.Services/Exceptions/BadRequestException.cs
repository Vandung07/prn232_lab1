namespace PRN232.LAB1.Services.Exceptions;

public sealed class BadRequestException : Exception
{
    public BadRequestException(string error)
        : base(error)
    {
        Errors = [error];
    }

    public BadRequestException(IEnumerable<string> errors)
        : base("The request is invalid.")
    {
        Errors = errors.ToArray();
    }

    public IReadOnlyCollection<string> Errors { get; }
}
