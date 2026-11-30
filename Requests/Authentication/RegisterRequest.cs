namespace Projects_And_Tasks_Management_WebAPI.Requests.Authentication;

public class RegisterRequest
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? UserName { get; set; }
    public string? Password { get; set; }
}