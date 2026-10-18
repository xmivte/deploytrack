namespace DeployTrack.Api.Errors;

// Thrown by services when a resource does not exist. ApiExceptionHandler turns it into 404.
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
