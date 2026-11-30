namespace Projects_And_Tasks_Management_WebAPI.Responses;

public class TokenResponse
{
    public string? AccessToken { get; set; }
    public DateTime ExpiresAt { get; set; }
}