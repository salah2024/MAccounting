using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.DocumentSection.CostCenter.Queries.GetGenerateCodeForCostCenterInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetGenerateCodeForCostCenterInsert;

namespace Accounting.Application.Services.DocumentSection.CostCenter.Queries.GetGenericCodeForCostCenterInsert;

public class GetGenerateCodeForCostCenterInsertService: IGetGenerateCodeForCostCenterInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetGenerateCodeForCostCenterInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForCostCenterInsertDto> GetGenerateCodeForCostCenterInsert(RequestGetGenerateCodeForCostCenterInsertDto request)
    {
        try
        {
            string getParentCode = "";
            if (request.ParentId != null)
            {
                getParentCode = _context.CostCenters.Where(c => c.ID == request.ParentId).FirstOrDefault().Code;
            }

            var getLastCode1 = _context.CostCenters.Where(c => c.ParentId == request.ParentId).Select(item => new CostCenterDto
            {
                Code = item.Code,
                dCode = decimal.Parse(item.Code),
            }).ToList();

            var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode)
                .FirstOrDefault();
            if (getLastCode == null)
            {
                return new ResultDto<ResultGetGenerateCodeForCostCenterInsertDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForCostCenterInsertDto()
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
                    string strNewCode = (long.Parse(getLastCode.Code.Substring(getLastCode.Code.Length - intLengthCode, intLengthCode)) + 1)
                        .ToString(strZero);
                    return new ResultDto<ResultGetGenerateCodeForCostCenterInsertDto>()
                    {
                        IsSuccess = true,
                        Message = "the code was return correctly",
                        Data = new ResultGetGenerateCodeForCostCenterInsertDto()
                        {
                            Code = (getParentCode != "0" ? getParentCode + strNewCode : strNewCode)
                        }
                    };
                }
                else
                {
                    return new ResultDto<ResultGetGenerateCodeForCostCenterInsertDto>()
                    {
                        IsSuccess = false,
                        Message = "The code format is messed up",//فرمت کد بهم ریخته است
                        Data = new ResultGetGenerateCodeForCostCenterInsertDto()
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
            return new ResultDto<ResultGetGenerateCodeForCostCenterInsertDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetGenerateCodeForCostCenterInsertDto()
            };
        }  
    }
}

public class CostCenterDto
{
    public decimal dCode { get; set; }
    public string Code { get; set; }
}