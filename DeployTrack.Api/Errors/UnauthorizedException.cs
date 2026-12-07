namespace DeployTrack.Api.Errors;

// Thrown when credentials or a refresh token are wrong. ApiExceptionHandler turns it into 401.
public class UnauthorizedException : Exception
{
    public UnauthorizedException(string message) : base(message)
    {
    }
}
