using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Property.Queries.GetAllPropertyForCombo;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.Property.Queries.GetAllProperty;

public class GetAllPropertyForComboService: IGetAllPropertyForComboService
{
    private IDataBaseContext _context;
    private IAppLogService _appLogService;

    public GetAllPropertyForComboService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPropertyForComboDto>> GetAllPropertyForCombo(RequestGetAllPropertyForComboDto request)
    {
        try
        {
            int rowsCount = 0;
            if (request.PropertyNameForSearch.Length > 3)
            {
                var qurGetAllProperty = _context.Properties.Where(x => x.Name.Contains(request.PropertyNameForSearch)).Select(x => new ResultGetAllPropertyForComboDto()
                {
                    Id = x.ID,
                    Name = x.Name,
                }).ToList();
                if (qurGetAllProperty.Count() > 0)
                {
                    var result = qurGetAllProperty.ToList();
                    return new ResultDto<List<ResultGetAllPropertyForComboDto>>()
                    {
                        IsSuccess = true,
                        Message = "The list was returned correctly",
                        Data = result,
                        ListCount = rowsCount
                    };
                }
                else
                {
                    return new ResultDto<List<ResultGetAllPropertyForComboDto>>()
                    {
                        IsSuccess = true,
                        Message = "The list is empty",
                        Data = new List<ResultGetAllPropertyForComboDto>(),
                        ListCount = rowsCount
                    };
                }
            }
            else
            {
                return new ResultDto<List<ResultGetAllPropertyForComboDto>>()
                {
                    IsSuccess = false,
                    Message = "The length of the sent parameter for search is less than 3 characters",//طول پارامتر ارسالی برای جستجو زیر 3 کاراکتر است
                    Data = new List<ResultGetAllPropertyForComboDto>(),
                    ListCount = rowsCount
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while listing";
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
            return new ResultDto<List<ResultGetAllPropertyForComboDto>>()
            {
                IsSuccess = true,
                Message = strMessage,
                Data = new List<ResultGetAllPropertyForComboDto>(),
                ListCount = 0
            };
        }
    }
}