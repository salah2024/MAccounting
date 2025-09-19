using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAccountingHeadForDetails;

public interface IGetAccountingHeadForDetailsService
{
    public ResultDto<ResultAccountingHeadForDetailsDto> GetAccountingHeadForDetails(RequestAccountingHeadForDetailsDto Request);
}