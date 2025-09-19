using Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllNatureForAccountingHead;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllNatureForAccountingHead;

public interface IGetAllNatureForAccountingHeadService
{
    ResultDto<List<ResultGetAllNatureForAccountingHeadDto>> GetAllNatureForAccountingHead();
}