using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetGenerateCodeForSellFactorInsert;

public class GetGenerateCodeForSellFactorInsertService: IGetGenerateCodeForSellFactorInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetGenerateCodeForSellFactorInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }


    public ResultDto<ResultGetGenerateCodeForSellFactorDto> GetGenerateCodeForSellFactorInsert()
    {
        try
        {
            var getLastCode1 = _context.SellFactors.Select(item => new
            {
                code = item.Code,
                dcode = long.Parse(item.Code)
            }).ToList();
            var getLastCode = getLastCode1.OrderByDescending(c => c.dcode).FirstOrDefault();
            if (getLastCode == null)
            {
                return new ResultDto<ResultGetGenerateCodeForSellFactorDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForSellFactorDto()
                    {
                        code = "000001"
                    }
                };
            }
            else
            {
                int intLengthCode = getLastCode.code.Length;
                if (intLengthCode > 0)
                {
                    string strZero = "";
                    for (int i = 0; i < intLengthCode; i++)
                    {
                        strZero += "0";
                    }
                    string strNewCode = long.Parse((getLastCode.dcode + 1).ToString()).ToString(strZero);
                    return new ResultDto<ResultGetGenerateCodeForSellFactorDto>()
                    {
                        IsSuccess = true,
                        Message = "the code was return correctly",
                        Data = new ResultGetGenerateCodeForSellFactorDto()
                        {
                            code = strNewCode
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultGetGenerateCodeForSellFactorDto>()
                    {
                        IsSuccess = false,
                        Message = "The code format is messed up",//فرمت کد بهم ریخته است
                        Data = new ResultGetGenerateCodeForSellFactorDto()

                    };
                }
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "an error while returning code";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultGetGenerateCodeForSellFactorDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null

            };
        }
    }
}