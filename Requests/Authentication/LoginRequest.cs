namespace Projects_And_Tasks_Management_WebAPI.Requests.Authentication;

public class LoginRequest
{
    public string? UserName { get; set; }
    public string? Password { get; set; }
}