namespace safeusa.application.Exceptions
{
    /// <summary>Thrown when something doesn't exist or doesn't belong to the current user. The API turns it into 404.</summary>
    public class NotFoundException : Exception
    {
        public NotFoundException(string name) : base($"{name} was not found.") { }
    }
}
