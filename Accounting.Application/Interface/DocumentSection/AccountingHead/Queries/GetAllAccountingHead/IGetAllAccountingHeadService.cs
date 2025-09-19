using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;

public interface IGetAllAccountingHeadService
{
    public ResultDto<List<ResultGetAllAccountingHeadDto>> GetAllAccountingHead(RequestGetAllAccountingHeadDto request);
}