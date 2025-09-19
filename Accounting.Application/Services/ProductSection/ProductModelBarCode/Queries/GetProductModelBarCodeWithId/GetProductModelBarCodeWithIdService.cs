using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Queries;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetProductModelBarCodeWithId;

public class GetProductModelBarCodeWithIdService: IGetProductModelBarCodeWithIdService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public GetProductModelBarCodeWithIdService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<ResultGetProductModelBarCodeWithIdDto> GetProductModelBarCodeWithId(RequestGetProductModelBarCodeWithIdDto request)
    {
        try
        {
            ResultGetProductModelBarCodeWithIdDto result = _context.ProductModelBarcodes.Where(p => p.ID == request.ProductModelBarCodeId).Select(x =>
                new ResultGetProductModelBarCodeWithIdDto()
                {
                    BarCode = x.Barcode,
                    Name = x.BarcodeName,
                    Description = x.Description,
                }).FirstOrDefault();

            return new ResultDto<ResultGetProductModelBarCodeWithIdDto>()
            {
                IsSuccess = true,
                Message = "The record found",
                Data = result
            };
        }
        catch (Exception ex)
        {
            string strMessage = "An error occurred while getting record info";
            Guid UserId = new Guid();
            LoggPropertyDto loggProperty = new LoggPropertyDto
            {
                Url = MethodBase.GetCurrentMethod().DeclaringType.Name,
                Message = ex.Message,
                Logger = UserId.ToString(),
                logLevel = LogLevel.Error,
                ApplicationName = "Error"
            };
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            loggedSave.LoggedSaveMethod(loggProperty);
            return new ResultDto<ResultGetProductModelBarCodeWithIdDto>()
            {
                IsSuccess = false,
                Message = strMessage,
                Data = null
            };
        }
    }
}