using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelBarCode.Commands;

public class DeleteProductModelBarCodeService: IDeleteProductModelBarCodeService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteProductModelBarCodeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteProductModelBarCode(RequestDeleteProductModelBarcodeDto request)
    {
        try
        {
            var result = _context.ProductModelBarcodes.FirstOrDefault(c => c.ID == request.ProductModelBarcodeId);
            if (result != null)
            {
                result.IsDeleted = true;
                result.RemoveDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Delete was successful";

                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage//حذف با موفقیت انجام شد
                };
            }
            else
            {
                string strMessage = "The record was not found";

                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage//رکورد یافت نشد
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while deleting";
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