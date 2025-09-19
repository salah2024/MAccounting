using Accounting.Application.Services.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.DocumentSection.AutoDocumenting.Queries.GetAllAccountingHeadForAutoDoc;

public interface IGetAllAccountingHeadForAutoDocService
{
    ResultDto<List<ResultGetAllAccountingHeadForAutoDocDto>> GetAllAccountingHeadForAutoDoc();
}
