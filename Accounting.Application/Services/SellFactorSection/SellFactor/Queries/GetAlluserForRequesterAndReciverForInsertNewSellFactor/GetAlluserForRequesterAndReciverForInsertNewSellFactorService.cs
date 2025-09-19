using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.SellFactorSection.SellFactor.Queries.GetAlluserForRequesterAndReciverForInsertNewSellFactor;



public class GetAlluserForRequesterAndReciverForInsertNewSellFactorService: IGetAlluserForRequesterAndReciverForInsertNewSellFactorService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAlluserForRequesterAndReciverForInsertNewSellFactorService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAlluserForRequesterAndReciverForInsertNewSellFactorDto>> GetAlluserForRequesterAndReciverForInsertNewSellFactor()
    {
        try
        {
            ////
            //////
            ///بصورت جستجو بر اساس نام و نام خانوادگی و نام کاربری (که معمولا شماره موبایل) میباشد و بر اساس ورود سه کاراکتر جستجو شود
            ///در ابتدا 5 نفر برگشت داده شود و اگر کمتر از 5 نفر در سیستم بود همان تعداد برگشت شود
            List<ResultGetAlluserForRequesterAndReciverForInsertNewSellFactorDto> result = _context.Users.Select(
                item => new ResultGetAlluserForRequesterAndReciverForInsertNewSellFactorDto()
                {
                    UserId = item.Id,
                    ///
                    ///نام کابری نیز اضافه گردد 
                    FirstName = item.FirstName,
                    LastName = item.LastName
                }).ToList();

            return new ResultDto<List<ResultGetAlluserForRequesterAndReciverForInsertNewSellFactorDto>>()
            {
                IsSuccess = true,
                Message = "the list was return correctly",
                Data = result
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "an error while returning list";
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
            return new ResultDto<List<ResultGetAlluserForRequesterAndReciverForInsertNewSellFactorDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null

            };
        }
    }
}