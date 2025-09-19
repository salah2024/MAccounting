using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelBarCode.Commands;

public class InsertNewProductModelBarCodeService: IInsertNewProductModelBarCodeService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public InsertNewProductModelBarCodeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto InsertNewProductModelBarCode(NewProductModelBarCodeFrm Request)
    {
        try
        {
            clsProductModelBarcode productModelBarcode = new clsProductModelBarcode()
            {
                ProductModelId = Request.ProductModelId,
                Barcode = Request.BarCode,
                BarcodeName = Request.Name,
                Description = Request.Description
            };
            _context.ProductModelBarcodes.Add(productModelBarcode);
            _context.SaveChanges();
            return new ResultDto()
            {
                IsSuccess = true,
                Message = "insert was done correctly",
            };
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while inserting";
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

            return new ResultDto()
            {
                IsSuccess = false,
                Message = strMessage
            };
        }
    }
}