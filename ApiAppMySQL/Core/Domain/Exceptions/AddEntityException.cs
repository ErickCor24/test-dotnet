namespace ApiAppMySQL.Core.Domain.Exceptions
{
    public class AddEntityException: Exception
    {

        public AddEntityException() : base("Error adding the entity.") { }
        public AddEntityException(string message) : base(message) { }

    }
}
