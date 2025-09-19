using Accounting.Application.Services.UserSection.Visitor.Queries.GetAllVisitorForCombo;
using Accounting.Common.Dto;

namespace Accounting.Application.Interface.UserSection.Visitor.Queries.GetAllVisitorForCombo;

public interface IGetAllVisitorForComboService
{
    Task<ResultDto<ResultGetAllVisitorForComboDto>> ExecuteAsync(RequestVisitorForCombo request);
}
