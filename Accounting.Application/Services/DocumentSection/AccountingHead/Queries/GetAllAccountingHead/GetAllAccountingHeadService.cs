using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.DocumentSection.AccountingHead.Queries.GetAllAccountingHead;

public class GetAllAccountingHeadService : IGetAllAccountingHeadService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllAccountingHeadService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllAccountingHeadDto>> GetAllAccountingHead(RequestGetAllAccountingHeadDto request)
    {
        List<ResultGetAllAccountingHeadDto> result = _context.AccountingHeads.OrderByDescending(x => x.InsertDateTime).Select(
            x => new ResultGetAllAccountingHeadDto()
            {
                AccountingHeadId = x.ID,
                ParentId = x.ParentId,
                Name = x.Name,
                Code = x.Code,
                QuickCode = x.QuickCode,
                IsHasChild = x.IsHasChild,
            }).ToList();

        return new ResultDto<List<ResultGetAllAccountingHeadDto>>()
        {
            IsSuccess = true,
            Message = "The list was returned correctly",
            Data = result,
            ListCount = result.Count
        };
    }
}