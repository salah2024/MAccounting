using Accounting.Application.Services.UserSection.User.Commands.InsertUser;
using Accounting.Application.Services.UserSection.User.Forms;
using Accounting.Common.Dto;
using Accounting.Common.Generate.Token;

namespace Accounting.Application.Interface.UserSection.User.Commands.InsertUser;

public interface IInsertUserService
{
    ResultWithValidationDto<ResultInsertUserDto> InsertUser(UserInsertFrm customerInsert, ResultGetTokenDto resultGetToken);
}