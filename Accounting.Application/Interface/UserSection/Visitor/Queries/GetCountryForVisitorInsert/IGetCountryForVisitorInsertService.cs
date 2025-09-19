using Accounting.Application.Services.UserSection.Visitor.Queries.GetCountryForVisitorInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetCountryForVisitorInsert;

public interface IGetCountryForVisitorInsertService
{
    ResultDto<List<ResultAllCountryForVisitorInsertDto>> GetCountryForVisitorInsert();
}