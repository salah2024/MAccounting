namespace Accounting.Application.Dtos;

public class RegisterUserEmailDto
{
    public string FullName { get; set; } = null!;

    public string Password { get; set; } = null!;

    public string ActivationLink { get; set; } = null!;
}
