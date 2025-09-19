using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetGenerateCodeForStoreHouseReceiptInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.StoreHouseReceiptSection.StoreHouseReceipt.Queries.GetGenerateCodeForStoreHouseReceipt;



public class GetGenerateCodeForStoreHouseReceiptInsertService : IGetGenerateCodeForStoreHouseReceiptInsertService
{
    private readonly IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetGenerateCodeForStoreHouseReceiptInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForStoreHouseReceiptInsertDto> GetGenerateCodeForStoreHouseReceiptInsert()
    {
        try
        {
            var getLastCode1 = _context.StoreHouseReceipts.Select(item => new
            {
                Code = item.Code,
                dCode = long.Parse(item.Code),
            }).ToList();

            var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode).FirstOrDefault();
            if (getLastCode == null)
            {
                return new ResultDto<ResultGetGenerateCodeForStoreHouseReceiptInsertDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForStoreHouseReceiptInsertDto()
                    {
                        Code = "000001",
                    }
                };
            }
            else
            {
                int intLengthCode = getLastCode.Code.Length;
                if (intLengthCode > 0)
                {
                    string strZero = "";
                    for (int i = 0; i < intLengthCode; i++)
                    {
                        strZero += "0";
                    }
                    string strNewCode = long.Parse((getLastCode.dCode + 1).ToString()).ToString(strZero);
                    return new ResultDto<ResultGetGenerateCodeForStoreHouseReceiptInsertDto>()
                    {
                        IsSuccess = true,
                        Message = "the code was return correctly",
                        Data = new ResultGetGenerateCodeForStoreHouseReceiptInsertDto()
                        {
                            Code = strNewCode
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultGetGenerateCodeForStoreHouseReceiptInsertDto>()
                    {
                        IsSuccess = false,
                        Message = "The code format is messed up",//فرمت کد بهم ریخته است
                        Data = new ResultGetGenerateCodeForStoreHouseReceiptInsertDto()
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
            return new ResultDto<ResultGetGenerateCodeForStoreHouseReceiptInsertDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}