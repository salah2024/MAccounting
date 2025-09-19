using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StorehouseSection.StorehouseArrangement.Queries.GetGenerateCodeForStorehouseArrangementInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StorehouseSection.StorehouseArrangement.Queries.GetGenerateCodeForStorehouseArrangementInsert;



public class GetGenerateCodeForStorehouseArrangementInsertService: IGetGenerateCodeForStorehouseArrangementInsertService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetGenerateCodeForStorehouseArrangementInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForStorehouseArrangementDto> GetGenerateCodeForStorehouseArrangementInsert(RequestGetGenericCodeForStorehouseArrangementInsertDto request)
    {
        try
        {
            string getParentCode = "";
            getParentCode = _context.Storehouses.Where(c => c.ID == request.ParentId).FirstOrDefault().Code;

            var getLastCode1 = _context.Storehouses.Where(c => c.ParentId == request.ParentId).Select(item => new StorehousesDto
            {
                Code = item.Code,
                dCode = decimal.Parse(item.Code),
            }).ToList();

            var getLastCode = getLastCode1.OrderByDescending(cc => cc.Code)
                .FirstOrDefault();
            if (getLastCode == null)
            {
                return new ResultDto<ResultGetGenerateCodeForStorehouseArrangementDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForStorehouseArrangementDto()
                    {
                        Code = (getParentCode != "0" ? getParentCode + "01" : "01")
                    }
                };
            }
            else
            {
                int intLengthCode = getLastCode.Code.Length - getParentCode.Length;
                if (intLengthCode > 0)
                {
                    string strZero = "";
                    for (int i = 0; i < intLengthCode; i++)
                    {
                        strZero += "0";
                    }
                    string strNewCode = (long.Parse(getLastCode.Code.Substring(getLastCode.Code.Length - intLengthCode, intLengthCode)) + 1).ToString(strZero);
                    return new ResultDto<ResultGetGenerateCodeForStorehouseArrangementDto>()
                    {
                        IsSuccess = true,
                        Message = "the code was return correctly",
                        Data = new ResultGetGenerateCodeForStorehouseArrangementDto()
                        {
                            Code = (getParentCode != "0" ? getParentCode + strNewCode : strNewCode)
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultGetGenerateCodeForStorehouseArrangementDto>()
                    {
                        IsSuccess = false,
                        Message = "The code format is messed up",//فرمت کد بهم ریخته است
                        Data = new ResultGetGenerateCodeForStorehouseArrangementDto()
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
            return new ResultDto<ResultGetGenerateCodeForStorehouseArrangementDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetGenerateCodeForStorehouseArrangementDto()
            };
        }
    }
}

public class StorehousesDto
{
    public decimal dCode { get; set; }
    public string Code { get; set; }
}