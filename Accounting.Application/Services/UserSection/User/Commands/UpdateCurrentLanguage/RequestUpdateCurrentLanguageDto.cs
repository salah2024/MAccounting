namespace Accounting.Application.Services.UserSection.User.Commands.UpdateCurrentLanguage;

public class RequestUpdateCurrentLanguageDto
{
    public Guid UserId { get; set; }
    public Guid LanguageId { get; set; }
}