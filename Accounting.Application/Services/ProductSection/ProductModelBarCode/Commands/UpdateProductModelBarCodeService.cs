using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModelBarCode.Cammands;
using Accounting.Application.Services.ProductSection.ProductModelBarCode.Forms;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModelBarCode.Commands;

public class UpdateProductModelBarCodeService: IUpdateProductModelBarCodeService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;
    public UpdateProductModelBarCodeService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto UpdateProductModelBarCode(UpdateProductModelBarCodeFrm reqFrm)
    {
        try
        {
            var result = _context.ProductModelBarcodes.FirstOrDefault(c => c.ID == reqFrm.Id);
            if (result != null)
            {
                result.BarcodeName = reqFrm.Name;
                result.Barcode = reqFrm.BarCode;
                result.Description = reqFrm.Description;
                result.UpdateDateTime = DateTime.Now;
                _context.SaveChanges();

                string strMessage = "Update was successful";
                return new ResultDto()
                {
                    IsSuccess = true,
                    Message = strMessage
                };
            }
            else
            {
                string strMessage = "The record was not found";
                return new ResultDto()
                {
                    IsSuccess = false,
                    Message = strMessage
                };
            }
        }
        catch (Exception ex)
        {
            LoggedSave loggedSave = new LoggedSave(_appLogService);
            string strMessage = "An error occurred while updating";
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