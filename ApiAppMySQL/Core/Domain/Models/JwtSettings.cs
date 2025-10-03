namespace ApiAppMySQL.Core.Domain.Models
{
    public class JwtSettings
    {

        public string SecretKey { get; set; } = String.Empty;
        public string Issuer { get; set; } = String.Empty;
        public string Audience { get; set; } = String.Empty;
        public int ExpireMinutes { get; set; }

    }
}
