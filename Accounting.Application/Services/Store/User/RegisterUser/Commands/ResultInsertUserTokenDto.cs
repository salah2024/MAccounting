using static Accounting.Domain.Entities.Identity.clsUserToken;

namespace Accounting.Application.Services.Store.User.RegisterUser.Commands;

public class ResultInsertUserTokenDto
{
    public Guid UserId { get; set; }
    public string TokenNumber { get; set; }
    public purpose SendPurpose { get; set; }
    public DateTime InsertDate { get; set; }
}