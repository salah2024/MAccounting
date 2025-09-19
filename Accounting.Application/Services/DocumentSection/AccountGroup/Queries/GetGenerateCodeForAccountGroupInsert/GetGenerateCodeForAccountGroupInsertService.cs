using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.AccountGroup.Queries.GetGenerateCodeForAccountGroupInsert;
using Accounting.Common.Dto;
using DbLogger.Core.Application;

namespace Accounting.Application.Services.DocumentSection.AccountGroup.Queries.GetGenerateCodeForAccountGroupInsert;

public class GetGenerateCodeForAccountGroupInsertService : IGetGenerateCodeForAccountGroupInsertService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetGenerateCodeForAccountGroupInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForAccountGroupInsertDto> GetGenerateCodeForAccountGroupInsert()
    {
        string Code = "";
        var getLastCode = _context.AccountingHeads.Where(x => x.ParentId == null).OrderByDescending(x => x.Code)
            .Select(
                x => new ResultGetGenerateCodeForAccountGroupInsertDto()
                {
                    Code = x.Code,
                }).FirstOrDefault();

        if (getLastCode != null)
        {
            int intLengthCode = getLastCode.Code.Length;
            string strZero = "";
            for (int i = 0; i < intLengthCode; i++)
            {
                strZero += "0";
            }

            Code = (long.Parse(getLastCode.Code) + 1).ToString(strZero);
        }
        else
            Code = "1";

        string strMessage = "The code was sent successfully";
        return new ResultDto<ResultGetGenerateCodeForAccountGroupInsertDto>()
        {
            IsSuccess = true,
            Message = strMessage,
            Data = new ResultGetGenerateCodeForAccountGroupInsertDto()
            {
                Code = Code
            }
        };
    }
}