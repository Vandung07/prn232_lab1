namespace PRN232.LAB1.Services.Exceptions;

public sealed class NotFoundException(string message) : Exception(message);
