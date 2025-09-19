using Accounting.Application.Services.OtherSection.DBBackUp.Commands.RestoreBackUp;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.OtherSection.DBBackUp.Commands.RestoreBackUp;

public interface IRestoreBackUpService
{
    ResultDto RestoreBackUp(RequestRestoreBackUpDto request);
}