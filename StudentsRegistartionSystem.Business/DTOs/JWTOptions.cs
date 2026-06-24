namespace StudentsRegisterSystem.Business.DTOs;

public class JWTOptions
{
    public string SecretKey { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpiredDate { get; set; }
}
