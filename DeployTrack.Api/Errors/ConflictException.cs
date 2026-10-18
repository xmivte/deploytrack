namespace DeployTrack.Api.Errors;

// Thrown by services when a request clashes with existing data, for example a duplicate
// name. ApiExceptionHandler turns it into 409.
public class ConflictException : Exception
{
    public ConflictException(string message) : base(message)
    {
    }
}
