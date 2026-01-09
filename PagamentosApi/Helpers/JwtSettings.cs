namespace PagamentosApi.Helpers
{
    public class JwtSettings
    {
        public string Key { get; set; } = "chave-super-secreta-que-deve-ser-grande";
        public string Issuer { get; set; } = "PagamentosApi";
        public string Audience { get; set; } = "PagamentosApp";
        public int ExpirationMinutes { get; set; } = 120;
    }
}
