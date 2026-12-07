namespace DeployTrack.Api.Errors;

// Thrown when the user is logged in but may not touch this particular resource, for
// example someone else's deployment. ApiExceptionHandler turns it into 403.
public class ForbiddenException : Exception
{
    public ForbiddenException(string message) : base(message)
    {
    }
}
