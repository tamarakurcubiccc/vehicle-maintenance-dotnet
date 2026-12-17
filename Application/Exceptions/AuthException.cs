namespace Application.Exceptions
{
    public class AuthException : Exception
    {
        public AuthException() : base("Invalid email or password.")
        {
        }
    }
}