using System.Reflection;
using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.Product.Queries.GetAllPricingTypeForInsertProduct;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Accounting.Application.Services.StorehouseSection.Product.Queries.GetAllPricingTypeForInsertProduct;

public class GetAllPricingTypeForInsertProductService: IGetAllPricingTypeForInsertProductService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetAllPricingTypeForInsertProductService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }

    public ResultDto<List<ResultGetAllPricingTypeForInsertProductDto>> GetAllPricingTypeForInsertProduct()
    {
        try
        {
            List<ResultGetAllPricingTypeForInsertProductDto> result = _context.BaseInfos
                .Where(b => b.BaseInfoType.Name == "").Include(i => i.BaseInfoType).Select(x =>
                    new ResultGetAllPricingTypeForInsertProductDto()
                    {
                        PricingTypeId = x.ID,
                        PricingTypeName = x.Name
                    }).ToList();
            return new ResultDto<List<ResultGetAllPricingTypeForInsertProductDto>>()
            {
                IsSuccess = true,
                Message = "The list was returned correctly",
                Data = result
            };
        }
        catch (Exception e)
        {
            string strMessage = "Error In System";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = e.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<List<ResultGetAllPricingTypeForInsertProductDto>>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = new List<ResultGetAllPricingTypeForInsertProductDto>()
            };

        }
    }
}