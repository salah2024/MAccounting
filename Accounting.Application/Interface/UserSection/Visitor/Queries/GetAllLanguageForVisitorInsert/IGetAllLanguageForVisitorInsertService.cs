using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllLanguageForVisitorInsert;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllLanguageForVisitorInsert;

public interface IGetAllLanguageForVisitorInsertService
{
    ResultDto<List<ResultGetAllLanguageForVisitorDto>> GetAllLanguageForVisitorInsert();
}