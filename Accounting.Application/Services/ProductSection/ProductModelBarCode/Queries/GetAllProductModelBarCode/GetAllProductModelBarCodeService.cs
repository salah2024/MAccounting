using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Queries;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelBarCode.Queries.GetAllProductModelBarCode;

public class GetAllProductModelBarCodeService: IGetAllProductModelBarCodeService
{
    private readonly IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public GetAllProductModelBarCodeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto<List<ResultGetAllProductModelBarCodeDto>> GetAllProductModelBarCode(RequestGetAllProductModelBarCodeDto Request)
    {
        try
        {
            List<ResultGetAllProductModelBarCodeDto> lstProductModelBarcode = _context.ProductModelBarcodes.Where(x => x.ProductModelId == Request.ProductModelId)
                .Select(p => new ResultGetAllProductModelBarCodeDto()
                {
                    Id = p.ID,
                    Name = p.BarcodeName,
                    Description = p.Description,
                    BarCode = p.Barcode
                }).ToList();
            string strMessage = "The list was returned correctly";
            return new ResultDto<List<ResultGetAllProductModelBarCodeDto>>()
            {
                Data = lstProductModelBarcode,
                IsSuccess = true,
                Message = strMessage,
                ListCount = lstProductModelBarcode.Count
            };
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

            return new ResultDto<List<ResultGetAllProductModelBarCodeDto>>()
            {
                IsSuccess = false,
                Message = strMessage,//خطا در لیست گیری صورت گرفت
                Data = null
            };
        }
    }
}