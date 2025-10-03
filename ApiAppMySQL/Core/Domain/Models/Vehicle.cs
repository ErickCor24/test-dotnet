namespace ApiAppMySQL.Core.Domain.Models
{
    public class Vehicle
    {

        public int Id { get; set; }
        public double Price { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;


    }
}
