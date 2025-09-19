using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadWithId;

public interface IGetAccountingHeadWithIdService
{
    public ResultDto<ResultAccountingHeadDto> GetAccountingHeadWithId(RequestAccountingHeadDto Request);
}