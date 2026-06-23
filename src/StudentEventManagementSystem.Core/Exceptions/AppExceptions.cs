namespace StudentEventManagementSystem.Core.Exceptions
{
    /// <summary>
    /// Thrown when a requested resource (event, student, registration, etc.) does not exist.
    /// Mapped to HTTP 404 by the global exception handling middleware.
    /// </summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when a request conflicts with the current state of the resource,
    /// e.g. duplicate registration, duplicate feedback, or an event that is already full.
    /// Mapped to HTTP 409 by the global exception handling middleware.
    /// </summary>
    public class ConflictException : Exception
    {
        public ConflictException(string message) : base(message) { }
    }

    /// <summary>
    /// Thrown when a request is well-formed but violates a business rule,
    /// e.g. submitting feedback before an event has taken place.
    /// Mapped to HTTP 400 by the global exception handling middleware.
    /// </summary>
    public class BadRequestException : Exception
    {
        public BadRequestException(string message) : base(message) { }
    }
}
