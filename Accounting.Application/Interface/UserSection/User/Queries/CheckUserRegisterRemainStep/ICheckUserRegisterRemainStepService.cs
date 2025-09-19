using Accounting.Application.Services.UserSection.User.Queries.CheckUserRegisterStepNum;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.User.Queries.CheckUserRegisterRemainStep;

public interface ICheckUserRegisterRemainStepService
{
    ResultDto<List<ResultUserRegisterRemainStepDto>> CheckUserRegisterRemainStep(RequestCheckUserRegisterRemainStepDto Request);
}