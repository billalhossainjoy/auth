namespace Auth.Dto;

public class CreateUserDto
{
    public string UserName { get; set; }
    public string HashPassword { get; set; }
    public string Roles { get; set; }
}

public class LoginDto
{
    public string UserName { get; set; }
    public string Password { get; set; }
}