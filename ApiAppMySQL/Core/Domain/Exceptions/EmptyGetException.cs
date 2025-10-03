namespace ApiAppMySQL.Core.Domain.Exceptions
{
    public class EmptyGetException: Exception
    {

        public EmptyGetException() : base("No items found.") { }

        public EmptyGetException(string message) : base(message) { }
    }
}
