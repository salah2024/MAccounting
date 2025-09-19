using System.ComponentModel.DataAnnotations;

namespace Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterStepNum;

public class RequestCheckUserRegisterRemainStepDto
{
    [Required]
    public Guid UserInfoId { get; set; }
}