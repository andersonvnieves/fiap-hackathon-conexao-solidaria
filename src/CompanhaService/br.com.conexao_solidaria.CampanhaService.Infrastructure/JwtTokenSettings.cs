namespace br.com.conexao_solidaria.CampanhaService.Infrastructure;

public class JwtTokenSettings
{
    public required string Issuer { get; set; }
    public required string Audience { get; set; }
    public required string Key { get; set; }
    public int TokenTtlInMinutes { get; set; }
}