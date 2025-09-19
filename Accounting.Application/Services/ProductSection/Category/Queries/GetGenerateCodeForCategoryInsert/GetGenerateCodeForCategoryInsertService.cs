using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Category.Queries.GetGenerateCodeForCategoryInsert;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Category.Queries.GetGenerateCodeForCategoryInsert;

public class GetGenerateCodeForCategoryInsertService: IGetGenerateCodeForCategoryInsertService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;
    public GetGenerateCodeForCategoryInsertService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetGenerateCodeForCategoryInsertDto> GetGenerateCodeForCategoryInsert(RequestGetGenerateCodeForCategoryInsertDto request)
    {
        try
        {
            string getParentCode = "";
            if (request.ParentId != null)
            {
                getParentCode = _context.Categories.Where(c => c.ID == request.ParentId).FirstOrDefault().Code;
            }

            var getLastCode1 = _context.Categories.Where(c => c.ParentId == request.ParentId).Select(item => new CategoryDto
            {
                Code = item.Code,
                dCode = decimal.Parse(item.Code),
            }).ToList();

            var getLastCode = getLastCode1.OrderByDescending(cc => cc.dCode).FirstOrDefault();
            if (getLastCode == null)
            {
                return new ResultDto<ResultGetGenerateCodeForCategoryInsertDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForCategoryInsertDto()
                    {
                        Code = (getParentCode != "0" ? getParentCode + "01" : "01")
                    }
                };
            }
            else
            {
                int intLengthCode = getLastCode.Code.Length - getParentCode.Length;
                string strZero = "";
                for (int i = 0; i < intLengthCode; i++)
                {
                    strZero += "0";
                }
                string strNewCode = (long.Parse(getLastCode.Code.Substring(getLastCode.Code.Length - intLengthCode, intLengthCode)) + 1).ToString(strZero);
                return new ResultDto<ResultGetGenerateCodeForCategoryInsertDto>()
                {
                    IsSuccess = true,
                    Message = "the code was return correctly",
                    Data = new ResultGetGenerateCodeForCategoryInsertDto()
                    {
                        Code = (getParentCode != "0" ? getParentCode + strNewCode : strNewCode)
                    }
                };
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
            return new ResultDto<ResultGetGenerateCodeForCategoryInsertDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new ResultGetGenerateCodeForCategoryInsertDto()
            };
        }
    }
}

public class CategoryDto
{
    public decimal dCode { get; set; }
    public string Code { get; set; }
}