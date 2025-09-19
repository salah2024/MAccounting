using Accounting.Application.Interface.OtherSection.Context;
using Accounting.Application.Interface.ProductSection.ProductModel.Commands.DeleteProductModel;
using Accounting.Common.Dto;
using Accounting.Common.LoggedSave;
using Accounting.Domain.Entities.Product;
using DbLogger.Core.Application;
using Microsoft.Extensions.Logging;
using System.Reflection;

namespace Accounting.Application.Services.ProductSection.ProductModel.Commands.DeleteProductModel;

public class DeleteProductModelService: IDeleteProductModelService
{
    private IDataBaseContext _context;
    private readonly IAppLogService _appLogService;

    public DeleteProductModelService(IDataBaseContext context, IAppLogService appLogService)
    {
        _context = context;
        _appLogService = appLogService;
    }
    public ResultDto DeleteProductModel(RequestDeleteProductModelDto request)
    {
        try
        {
            var result = _context.ProductModels.FirstOrDefault(c => c.ID == request.ProductModelId);
            if (result != null)
            {
                Guid gProductId=result.ProductId;
                List<clsProductModel> lstproductModel = _context.ProductModels.Where(c => c.ProductId == gProductId).ToList();
                if (lstproductModel.Count > 1)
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
                    string strMessage = "Cannot delete model,The product must have at least one model ";//کالا باید حداقل یک مدل داشته باشد

                    return new ResultDto()
                    {
                        IsSuccess = false,
                        Message = strMessage
                    };
                }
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