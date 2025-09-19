using Accounting.Common.Dto;

namespace Accounting.Application.Interface.OtherSection.DBBackUp.Commands.TakeBackUp;

public interface ITakeBackUpService
{
    Task<ResultDto> BackupDatabase();
}